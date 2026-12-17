using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Models.Responses;

namespace Comercio.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<Product> CreateAsync(
        ProductWriteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> UpdateAsync(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<PagedResult<Product>> SearchAsync(
        ProductSearchRequest request,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default
    );
}
