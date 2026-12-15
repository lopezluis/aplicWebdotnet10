using Comercio.Api.Models;

namespace Comercio.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
