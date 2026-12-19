using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class SalePaymentRequest
{
    [Required]
    [StringLength(20)]
    public string PaymentMethod { get; set; } = string.Empty;

    public decimal ReceivedAmount { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }
}
