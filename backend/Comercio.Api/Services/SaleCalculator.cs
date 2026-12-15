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

        decimal grossSubtotal = RoundMoney(
            quantity * product.SalePrice
        );

        decimal vatRate = product.VatRate;

        decimal netAmount = RoundMoney(
            grossSubtotal / (1m + vatRate / 100m)
        );

        decimal vatAmount = RoundMoney(
            netAmount * vatRate / 100m
        );

        decimal total = netAmount + vatAmount;

        return new SaleItem
        {
            ProductId = product.Id,

            Quantity = quantity,

            UnitPrice = product.SalePrice,

            DiscountAmount = 0m,

            GrossSubtotal = grossSubtotal,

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
