using System.Security.Cryptography;
using Comercio.Api.Exceptions;
using Comercio.Api.Models;
using Comercio.Api.Models.Requests;
using Comercio.Api.Models.Responses;
using Comercio.Api.Repositories;

namespace Comercio.Api.Services;

public sealed class ProductService : IProductService
{
    private static readonly HashSet<string> AllowedSortColumns =
    [
        "code",
        "name",
        "barcode",
        "salePrice",
        "stock"
    ];
    private readonly IProductRepository _repository;
    private static readonly HashSet<decimal> AllowedVatRates =
    [
        0m,
        2.5m,
        5m,
        10.5m,
        21m,
        27m
    ];
    private static readonly HashSet<string> AllowedVatCategories =
    [
        "TAXED",
        "EXEMPT",
        "NOT_TAXED"
    ];

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // --------------------------------------------------------
    // Obtener todos los productos
    // --------------------------------------------------------

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    // --------------------------------------------------------
    // Obtener un producto por su ID
    // --------------------------------------------------------

    public Task<Product?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        return _repository.GetByIdAsync(
            id,
            cancellationToken
        );
    }

    private static string GenerateProductCode()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        var code = new char[6];

        for (int i = 0; i < 3; i++)
        {
            code[i] = letters[
                RandomNumberGenerator.GetInt32(letters.Length)
            ];
        }

        int number = RandomNumberGenerator.GetInt32(1000);

        code[3] = (char)('0' + number / 100);
        code[4] = (char)('0' + number / 10 % 10);
        code[5] = (char)('0' + number % 10);

        return new string(code);
    }

    // --------------------------------------------------------
    // Crear un producto
    // --------------------------------------------------------

    public async Task<Product> CreateAsync(
        ProductWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateCategoryAsync(
            request.CategoryId,
            cancellationToken
        );

        ValidateVat(
            request.VatRate,
            request.VatCategory
        );

        var product = MapRequest(request);

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            product.Code = GenerateProductCode();
        }

        return await _repository.CreateAsync(
            product,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Modificar un producto
    // --------------------------------------------------------

    public async Task<bool> UpdateAsync(
        long id,
        ProductWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        await ValidateCategoryAsync(
            request.CategoryId,
            cancellationToken
        );
        ValidateVat(
            request.VatRate,
            request.VatCategory
        );

        var product = MapRequest(request);

        return await _repository.UpdateAsync(
            id,
            product,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Dar de baja un producto
    // --------------------------------------------------------

    public Task<bool> DeactivateAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        return _repository.DeactivateAsync(
            id,
            cancellationToken
        );
    }

    // --------------------------------------------------------
    // Validar identificador
    // --------------------------------------------------------

    private static void ValidateId(long id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException (nameof(id), "El identificador debe ser mayor que cero.");
        }
    }

    // --------------------------------------------------------
    // Validar categoría
    // --------------------------------------------------------

    private async Task ValidateCategoryAsync(
        long? categoryId,
        CancellationToken cancellationToken)
    {
        if (categoryId is null)
        {
            return;
        }

        if (categoryId <= 0)
        {
            throw new ProductCategoryNotFoundException(
                categoryId.Value
            );
        }

        var exists = await _repository.CategoryExistsAsync(
            categoryId.Value,
            cancellationToken
        );

        if (!exists)
        {
            throw new ProductCategoryNotFoundException(
                categoryId.Value
            );
        }
    }

    // --------------------------------------------------------
    // Convertir solicitud en modelo Product
    // --------------------------------------------------------

    private static Product MapRequest(
        ProductWriteRequest request)
    {
        return new Product
        {
            CategoryId = request.CategoryId,

            Code = request.Code?.Trim() ?? string.Empty,

            Barcode = NormalizeOptionalString(request.Barcode),

            Name = request.Name.Trim(),

            Description = NormalizeOptionalString(
                request.Description
            ),

            Unit = request.Unit.Trim(),

            PurchasePrice = request.PurchasePrice,

            SalePrice = request.SalePrice,

            MinStock = request.MinStock,

            VatRate = request.VatRate,

            VatCategory = request.VatCategory
                .Trim()
                .ToUpperInvariant(),
        };
    }

    private static string? NormalizeOptionalString(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
        ? null
        : value.Trim();
    }

    public async Task<PagedResult<Product>> SearchAsync(
        ProductSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Page < 1)
            throw new ArgumentOutOfRangeException(nameof(request.Page));

        if (request.PageSize < 1 || request.PageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(request.PageSize));

        if (request.CategoryId is <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.CategoryId));

        var sortDirection = request.SortDirection.Trim().ToLowerInvariant();

        if (sortDirection is not ("none" or "asc" or "desc"))
        {
            throw new ArgumentException("La dirección de ordenamiento no es válida.");
        }

        if (sortDirection != "none")
        {
            if (string.IsNullOrWhiteSpace(request.SortBy) ||
                !AllowedSortColumns.Contains(request.SortBy))
            {
                throw new ArgumentException("La columna de ordenamiento no es válida.");
            }
        }
        else
        {
            request.SortBy = null;
        }

        string? search = string.IsNullOrWhiteSpace(request.Q) ? null : request.Q.Trim();

        long offset = (long)(request.Page - 1) * request.PageSize;

        var (items, totalItems) = await _repository.SearchAsync(
            search,
            request.CategoryId,
            request.PageSize,
            offset,
            request.SortBy,
            sortDirection,
            cancellationToken);

        long totalPages = totalItems == 0 ? 0 : (totalItems + request.PageSize - 1) / request.PageSize;

        return new PagedResult<Product>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    private static void ValidateVat(
        decimal vatRate,
        string? vatCategory)
    {
        if (!AllowedVatRates.Contains(vatRate))
        {
            throw new ArgumentException(
                "La tasa de IVA no es válida."
            );
        }

        string category = vatCategory?
        .Trim()
        .ToUpperInvariant() ?? string.Empty;

        if (!AllowedVatCategories.Contains(category))
        {
            throw new ArgumentException(
                "La categoría de IVA no es válida."
            );
        }

        if (category != "TAXED" && vatRate != 0m)
        {
            throw new ArgumentException(
                "Los productos exentos o no gravados deben tener una tasa de IVA igual a cero."
            );
        }
    }

    // --------------------------------------------------------
    // Obtener un producto por su código de barras
    // --------------------------------------------------------

    public Task<Product?> GetByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            throw new ArgumentException(
                "El código de barras es obligatorio.",
                nameof(barcode)
            );
        }

        return _repository.GetByBarcodeAsync(
            barcode.Trim(),
            cancellationToken
        );
    }
}
