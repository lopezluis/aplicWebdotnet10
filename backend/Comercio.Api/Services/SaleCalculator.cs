using Comercio.Api.Models;

namespace Comercio.Api.Services;

public static class SaleCalculator
{
    public static SaleItem CalculateItem(
        Product product,
        decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "La cantidad debe ser mayor que cero."
            );
        }

        if (quantity != decimal.Round(quantity, 3))
        {
            throw new ArgumentException(
                "La cantidad admite hasta tres decimales."
            );
        }

        // Precio de venta sin IVA.

        decimal netAmount = RoundMoney(
            quantity * product.SalePrice
        );

        decimal vatRate = product.VatRate;

        // Calcular IVA solamente para productos gravados.

        decimal vatAmount = 0m;

        if (product.VatCategory == "TAXED")
        {
            vatAmount = RoundMoney(
                netAmount * vatRate / 100m
            );
        }

        decimal total = RoundMoney(
            netAmount + vatAmount
        );

        return new SaleItem
        {
            ProductId = product.Id,

            Quantity = quantity,

            UnitPrice = product.SalePrice,

            DiscountAmount = 0m,

            GrossSubtotal = total,

            Subtotal = netAmount,

            NetAmount = netAmount,

            VatRate = vatRate,

            VatCategory = product.VatCategory,

            VatAmount = vatAmount,

            Total = total,

            ProductCode = product.Code,

            Description = product.Name,

            Unit = product.Unit
        };
    }

    public static decimal RoundMoney(decimal amount)
    {
        return decimal.Round(
            amount,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}
