using Comercio.Api.Models.Requests;

namespace Comercio.Api.Repositories;

public interface ISaleRepository
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        long cashSessionId,
        short saleType,
        short pointOfSale,
        CancellationToken cancellationToken = default
    );
}
