using Comercio.Api.Models.Requests;

namespace Comercio.Api.Interfaces;

public interface ISaleService
{
    Task<long> CreateAsync(
        SaleCreateRequest request,
        long userId,
        CancellationToken cancellationToken = default
    );
}
