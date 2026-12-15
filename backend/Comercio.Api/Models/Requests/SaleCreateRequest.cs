using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class SaleCreateRequest
{
    public long? CustomerId { get; set; }

    [Required]
    [StringLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    public short? CustomerDocumentType { get; set; }

    [StringLength(20)]
    public string? CustomerDocumentNumber { get; set; }

    [StringLength(50)]
    public string? CustomerTaxCondition { get; set; }

    [StringLength(200)]
    public string? CustomerAddress { get; set; }

    public long? CashSessionId { get; set; }

    public List<SaleItemRequest> Items { get; set; } = [];

    public List<SalePaymentRequest> Payments { get; set; } = [];
}
