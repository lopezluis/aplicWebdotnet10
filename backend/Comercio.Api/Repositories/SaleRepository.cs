using Comercio.Api.Data;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Services;
using Npgsql;
using NpgsqlTypes;

namespace Comercio.Api.Repositories;

public sealed class SaleRepository : ISaleRepository
{
    private readonly Database _database;

    public SaleRepository(Database database)
    {
        _database = database;
    }

    public async Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        long cashSessionId,
        short saleType,
        short pointOfSale,
        CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new ArgumentException(
                "La venta debe contener al menos un producto."
            );
        }

        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario no es válido."
            );
        }

        if (cashSessionId <= 0)
        {
            throw new ArgumentException(
                "El identificador de la sesión de caja no es válido."
            );
        }

        await using var connection =
        await _database.OpenConnectionAsync(cancellationToken);

        await using var transaction =
        await connection.BeginTransactionAsync(cancellationToken);

        // 1. Obtener los productos y calcular los importes.

        var items = new List<SaleItem>();

        foreach (var requestedItem in request.Items)
        {
            const string productSql = """
            SELECT
            id,
            code,
            name,
            unit,
            sale_price,
            stock,
            active,
            vat_rate,
            vat_category
            FROM products
            WHERE id = @productId
            FOR UPDATE;
            """;

            Product product;

            await using (var command =
            new NpgsqlCommand(
                productSql,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue(
                    "productId",
                    requestedItem.ProductId
                );

                await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

                if (!await reader.ReadAsync(cancellationToken))
                {
                    throw new InvalidOperationException(
                        $"No existe el producto {requestedItem.ProductId}."
                    );
                }

                product = new Product
                {
                    Id = reader.GetInt64(0),
                    Code = reader.GetString(1),
                    Name = reader.GetString(2),
                    Unit = reader.GetString(3),
                    SalePrice = reader.GetDecimal(4),
                    Stock = reader.GetDecimal(5),
                    Active = reader.GetBoolean(6),
                    VatRate = reader.GetDecimal(7),
                    VatCategory = reader.GetString(8)
                };
            }

            if (!product.Active)
            {
                throw new InvalidOperationException(
                    $"El producto {product.Name} está inactivo."
                );
            }

            if (product.Stock < requestedItem.Quantity)
            {
                throw new InvalidOperationException(
                    $"Stock insuficiente para {product.Name}."
                );
            }

            // El precio y los datos fiscales proceden de PostgreSQL.

            var item = SaleCalculator.CalculateItem(
                product,
                requestedItem.Quantity
            );

            items.Add(item);
        }

        // 2. Calcular los importes de la cabecera.

        decimal subtotal = items.Sum(x => x.Subtotal);

        decimal discountTotal = items.Sum(x => x.DiscountAmount);

        decimal vatTotal = items.Sum(x => x.VatAmount);

        decimal otherTaxes = 0m;

        decimal total = items.Sum(x => x.Total);

        // 3. Validar y calcular los pagos.

        if (request.Payments.Count == 0)
        {
            throw new ArgumentException(
                "La venta debe contener al menos un pago."
            );
        }

        var validPaymentMethods = new HashSet<string>
        {
            "CASH",
            "DEBIT_CARD",
            "CREDIT_CARD",
            "TRANSFER",
            "OTHER"
        };

        decimal nonCashTotal = 0m;
        decimal cashReceivedTotal = 0m;

        foreach (var payment in request.Payments)
        {
            if (!validPaymentMethods.Contains(payment.PaymentMethod))
            {
                throw new ArgumentException(
                    $"El medio de pago {payment.PaymentMethod} no es válido."
                );
            }

            if (payment.ReceivedAmount <= 0 ||
                payment.ReceivedAmount !=
                SaleCalculator.RoundMoney(payment.ReceivedAmount))
            {
                throw new ArgumentException(
                    "El importe recibido debe ser positivo y tener dos decimales."
                );
            }

            if (payment.PaymentMethod == "CASH")
            {
                cashReceivedTotal += payment.ReceivedAmount;
            }
            else
            {
                nonCashTotal += payment.ReceivedAmount;
            }
        }

        if (nonCashTotal > total)
        {
            throw new InvalidOperationException(
                "Los pagos que no son en efectivo superan el total de la venta."
            );
        }

        decimal remainingAmount = total - nonCashTotal;

        if (cashReceivedTotal < remainingAmount)
        {
            throw new InvalidOperationException(
                "El importe recibido no alcanza para cubrir la venta."
            );
        }

        // El efectivo se aplica solamente hasta cubrir el importe pendiente.

        decimal changeAmount = cashReceivedTotal - remainingAmount;

        var calculatedPayments = new List<(
            string PaymentMethod,
            decimal Amount,
            decimal ReceivedAmount,
            string? Reference
        )>();

        // Primero se registran los medios que no son efectivo.

        foreach (var payment in request.Payments)
        {
            if (payment.PaymentMethod != "CASH")
            {
                calculatedPayments.Add((
                    payment.PaymentMethod,
                    payment.ReceivedAmount,
                    payment.ReceivedAmount,
                    payment.Reference
                ));
            }
        }

        // Después se distribuye el efectivo entre las entregas recibidas.

        decimal cashRemaining = remainingAmount;

        foreach (var payment in request.Payments)
        {
            if (payment.PaymentMethod != "CASH")
            {
                continue;
            }

            decimal appliedAmount = Math.Min(
                payment.ReceivedAmount,
                cashRemaining
            );

            if (appliedAmount > 0)
            {
                calculatedPayments.Add((
                    payment.PaymentMethod,
                    appliedAmount,
                    payment.ReceivedAmount,
                    payment.Reference
                ));

                cashRemaining -= appliedAmount;
            }
        }

        if (cashRemaining != 0)
        {
            throw new InvalidOperationException(
                "No fue posible distribuir correctamente los pagos."
            );
        }

        // 4. Insertar la cabecera de la venta.

        const string saleSql = """
        INSERT INTO sales
        (
            customer_id,
            user_id,
            cash_session_id,
            customer_name,
            customer_document_type,
            customer_document_number,
            customer_tax_condition,
            customer_address,
            sale_type,
            point_of_sale,
            status,
            arca_status,
            subtotal,
            discount_total,
            vat_total,
            other_taxes,
            total,
            change_amount
        )
        VALUES
        (
            @customerId,
            @userId,
            @cashSessionId,
            @customerName,
            @documentType,
            @documentNumber,
            @taxCondition,
            @address,
            @saleType,
            @pointOfSale,
            'ISSUED',
            'PENDING',
            @subtotal,
            @discountTotal,
            @vatTotal,
            @otherTaxes,
            @total,
            @changeAmount
        )
        RETURNING id;
        """;

        long saleId;

        await using (var command =
        new NpgsqlCommand(
            saleSql,
            connection,
            transaction))
        {
            command.Parameters.Add(
                "customerId",
                NpgsqlDbType.Bigint
            ).Value = (object?)request.CustomerId ?? DBNull.Value;

            command.Parameters.AddWithValue("userId", userId);

            command.Parameters.AddWithValue(
                "cashSessionId",
                cashSessionId
            );

            command.Parameters.AddWithValue(
                "customerName",
                request.CustomerName
            );

            command.Parameters.Add(
                "documentType",
                NpgsqlDbType.Smallint
            ).Value = (object?)request.CustomerDocumentType ?? DBNull.Value;

            command.Parameters.Add(
                "documentNumber",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerDocumentNumber ?? DBNull.Value;

            command.Parameters.Add(
                "taxCondition",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerTaxCondition ?? DBNull.Value;

            command.Parameters.Add(
                "address",
                NpgsqlDbType.Varchar
            ).Value = (object?)request.CustomerAddress ?? DBNull.Value;

            command.Parameters.AddWithValue("saleType", saleType);

            command.Parameters.AddWithValue("pointOfSale", pointOfSale);

            command.Parameters.AddWithValue("subtotal", subtotal);

            command.Parameters.AddWithValue(
                "discountTotal",
                discountTotal
            );

            command.Parameters.AddWithValue("vatTotal", vatTotal);

            command.Parameters.AddWithValue("otherTaxes", otherTaxes);

            command.Parameters.AddWithValue("total", total);

            command.Parameters.AddWithValue(
                "changeAmount",
                changeAmount
            );

            saleId = Convert.ToInt64(
                await command.ExecuteScalarAsync(cancellationToken)
            );
        }

        // 5. Insertar los renglones y descontar el stock.

        foreach (var item in items)
        {
            const string stockSql = """
            UPDATE products
            SET stock = stock - @quantity
            WHERE id = @productId
            AND active = TRUE
            AND stock >= @quantity;
            """;

            await using (var command =
            new NpgsqlCommand(
                stockSql,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue(
                    "quantity",
                    item.Quantity
                );

                command.Parameters.AddWithValue(
                    "productId",
                    item.ProductId
                );

                int affectedRows =
                await command.ExecuteNonQueryAsync(cancellationToken);

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"No fue posible descontar el stock del producto {item.ProductCode}."
                    );
                }
            }

            const string itemSql = """
            INSERT INTO sale_items
            (
                sale_id,
             product_id,
             quantity,
             unit_price,
             discount_amount,
             subtotal,
             product_code,
             description,
             unit,
             net_amount,
             vat_rate,
             vat_category,
             vat_amount,
             total,
             gross_subtotal
            )
            VALUES
            (
                @saleId,
             @productId,
             @quantity,
             @unitPrice,
             @discountAmount,
             @subtotal,
             @productCode,
             @description,
             @unit,
             @netAmount,
             @vatRate,
             @vatCategory,
             @vatAmount,
             @total,
             @grossSubtotal
            );
            """;

            await using (var command =
            new NpgsqlCommand(
                itemSql,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("saleId", saleId);
                command.Parameters.AddWithValue("productId", item.ProductId);
                command.Parameters.AddWithValue("quantity", item.Quantity);
                command.Parameters.AddWithValue("unitPrice", item.UnitPrice);
                command.Parameters.AddWithValue("discountAmount", item.DiscountAmount);
                command.Parameters.AddWithValue("subtotal", item.Subtotal);
                command.Parameters.AddWithValue("productCode", item.ProductCode);
                command.Parameters.AddWithValue("description", item.Description);
                command.Parameters.AddWithValue("unit", item.Unit);
                command.Parameters.AddWithValue("netAmount", item.NetAmount);
                command.Parameters.AddWithValue("vatRate", item.VatRate);
                command.Parameters.AddWithValue("vatCategory", item.VatCategory);
                command.Parameters.AddWithValue("vatAmount", item.VatAmount);
                command.Parameters.AddWithValue("total", item.Total);
                command.Parameters.AddWithValue("grossSubtotal", item.GrossSubtotal);

                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            // Registrar el movimiento de salida de stock.

            const string movementSql = """
            INSERT INTO stock_movements
            (
                product_id,
             user_id,
             movement_type,
             quantity,
             sale_id,
             direction
            )
            VALUES
            (
                @productId,
             @userId,
             'SALE',
             @quantity,
             @saleId,
             'OUT'
            );
            """;

            await using (var command =
            new NpgsqlCommand(
                movementSql,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("productId", item.ProductId);
                command.Parameters.AddWithValue("userId", userId);
                command.Parameters.AddWithValue("quantity", item.Quantity);
                command.Parameters.AddWithValue("saleId", saleId);

                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        // 6. Registrar los pagos.

        foreach (var payment in calculatedPayments)
        {
            const string paymentSql = """
            INSERT INTO sale_payments
            (
                sale_id,
             payment_method,
             amount,
             received_amount,
             cash_session_id,
             reference,
             user_id
            )
            VALUES
            (
                @saleId,
             @paymentMethod,
             @amount,
             @receivedAmount,
             @cashSessionId,
             @reference,
             @userId
            );
            """;

            await using var command =
            new NpgsqlCommand(
                paymentSql,
                connection,
                transaction
            );

            command.Parameters.AddWithValue("saleId", saleId);

            command.Parameters.AddWithValue(
                "paymentMethod",
                payment.PaymentMethod
            );

            command.Parameters.AddWithValue(
                "amount",
                payment.Amount
            );

            command.Parameters.AddWithValue(
                "receivedAmount",
                payment.ReceivedAmount
            );

            command.Parameters.AddWithValue(
                "cashSessionId",
                cashSessionId
            );

            command.Parameters.Add(
                "reference",
                NpgsqlDbType.Varchar
            ).Value = (object?)payment.Reference ?? DBNull.Value;

            command.Parameters.AddWithValue("userId", userId);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        // 7. Confirmar todas las operaciones.

        await transaction.CommitAsync(cancellationToken);

        return saleId;
    }
}
