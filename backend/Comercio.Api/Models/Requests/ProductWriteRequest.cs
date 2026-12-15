using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class ProductWriteRequest : IValidatableObject
{
    private const decimal MaxPrice = 9999999999.9999m;
    private const decimal MaxStock = 99999999999.999m;

    public long? CategoryId { get; set; }

    [StringLength(40)]
    public string Code { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Barcode { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "unidad";

    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal MinStock { get; set; }

    public decimal VatRate { get; set; } = 21m;
    public string VatCategory { get; set; } = "TAXED";

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (PurchasePrice < 0 || PurchasePrice > MaxPrice)
            yield return new ValidationResult(
                "El precio de compra está fuera del rango permitido.",
                [nameof(PurchasePrice)]);

            if (SalePrice < 0 || SalePrice > MaxPrice)
                yield return new ValidationResult(
                    "El precio de venta está fuera del rango permitido.",
                    [nameof(SalePrice)]);

                if (MinStock < 0 || MinStock > MaxStock)
                    yield return new ValidationResult(
                        "El stock mínimo está fuera del rango permitido.",
                        [nameof(MinStock)]);
    }
}
