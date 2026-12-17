using Comercio.Api.Models;

namespace Comercio.Api.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<Product> CreateAsync(
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<bool> UpdateAsync(
        long id,
        Product product,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    Task<bool> CategoryExistsAsync(
        long categoryId,
        CancellationToken cancellationToken = default
    );

    Task<(IReadOnlyList<Product> Items, long TotalItems)> SearchAsync(
        string? search,
        long? categoryId,
        int pageSize,
        long offset,
        string? sortBy,
        string sortDirection,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default
    );
}
