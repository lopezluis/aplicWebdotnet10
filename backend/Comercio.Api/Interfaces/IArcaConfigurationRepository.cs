using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface IArcaConfigurationRepository
{
    Task<ArcaConfiguration?> GetActiveByInvoiceTypeAsync(
        short invoiceType,
        CancellationToken cancellationToken = default
    );
}
