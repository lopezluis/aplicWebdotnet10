using Comercio.Api.Models;

namespace Comercio.Api.Interfaces;

public interface ICashSessionRepository
{
    Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default
    );

    Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default
    );

    Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default
    );
}
