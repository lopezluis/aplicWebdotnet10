namespace Comercio.Api.Models.Requests;

public sealed class SaleItemRequest
{
    public long ProductId { get; set; }

    public decimal Quantity { get; set; }
}
