using Comercio.Api.Interfaces;
using Comercio.Api.Models;

namespace Comercio.Api.Services;

public sealed class CashSessionService : ICashSessionService
{
    private readonly ICashSessionRepository _repository;

    public CashSessionService(ICashSessionRepository repository)
    {
        _repository = repository;
    }

    public Task<CashSession?> GetCurrentAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetCurrentAsync(cancellationToken);
    }

    public Task<CashSession> OpenAsync(
        long userId,
        decimal openingAmount,
        CancellationToken cancellationToken = default)
    {
        ValidateUser(userId);
        ValidateAmount(openingAmount);

        return _repository.OpenAsync(
            userId,
            openingAmount,
            cancellationToken
        );
    }

    public Task<CashSession> CloseAsync(
        long userId,
        decimal closingAmount,
        CancellationToken cancellationToken = default)
    {
        ValidateUser(userId);
        ValidateAmount(closingAmount);

        return _repository.CloseAsync(
            userId,
            closingAmount,
            cancellationToken
        );
    }

    private static void ValidateUser(long userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException(
                "El usuario autenticado no es válido."
            );
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException(
                "El importe no puede ser negativo."
            );
        }

        if (amount > 999999999999.99m)
        {
            throw new ArgumentException(
                "El importe supera el máximo permitido."
            );
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "El importe no puede tener más de dos decimales."
            );
        }
    }
}
