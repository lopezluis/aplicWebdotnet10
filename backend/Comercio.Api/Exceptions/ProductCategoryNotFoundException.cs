namespace Comercio.Api.Exceptions;

public sealed class ProductCategoryNotFoundException : Exception
{
    public ProductCategoryNotFoundException(long categoryId)
        : base($"No existe la categoría con ID {categoryId}.")
    {
    }
}
