namespace Comercio.Api.Models;

public sealed class SaleItem
{
    public long Id { get; set; }

    public long SaleId { get; set; }

    public long ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal Subtotal { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal NetAmount { get; set; }

    public decimal VatRate { get; set; }

    public string VatCategory { get; set; } = string.Empty;

    public decimal VatAmount { get; set; }

    public decimal Total { get; set; }

    public decimal GrossSubtotal { get; set; }
}
