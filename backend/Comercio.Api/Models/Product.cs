namespace Comercio.Api.Models;

public sealed class Product
{
    public long Id { get; set; }

    public long? CategoryId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Unit { get; set; } = "unidad";

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal Stock { get; set; }

    public decimal MinStock { get; set; }

    public bool Active { get; set; }

    public decimal VatRate { get; set; } = 21m;

    public string VatCategory { get; set; } = "TAXED";
}
