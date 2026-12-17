namespace Comercio.Api.Models;

public sealed class CashSession
{
    public long Id { get; set; }

    public long CashRegisterId { get; set; }

    public string CashRegisterName { get; set; } = string.Empty;

    public long OpenedBy { get; set; }

    public string OpenedByName { get; set; } = string.Empty;

    public long? ClosedBy { get; set; }

    public string? ClosedByName { get; set; }

    public DateTime OpenedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public decimal OpeningAmount { get; set; }

    public decimal? ClosingAmount { get; set; }

    public string Status { get; set; } = string.Empty;
}
