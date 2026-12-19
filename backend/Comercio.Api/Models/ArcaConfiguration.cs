namespace Comercio.Api.Models;

public sealed class ArcaConfiguration
{
    public long Id { get; set; }

    public string Environment { get; set; } = string.Empty;

    public string Cuit { get; set; } = string.Empty;

    public short PointOfSale { get; set; }

    public short InvoiceType { get; set; }

    public bool Active { get; set; }
}
