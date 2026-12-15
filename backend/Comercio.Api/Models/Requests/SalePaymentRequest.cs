namespace Comercio.Api.Models.Requests;

public sealed class SalePaymentRequest
{
    public string PaymentMethod { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Reference { get; set; }
}
