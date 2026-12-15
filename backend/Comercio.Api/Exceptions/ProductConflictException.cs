namespace Comercio.Api.Exceptions;

public sealed class ProductConflictException : Exception
{
    public ProductConflictException(string message)
        : base(message)
    {
    }
}
