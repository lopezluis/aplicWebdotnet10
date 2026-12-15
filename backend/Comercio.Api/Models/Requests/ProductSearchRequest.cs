using System.ComponentModel.DataAnnotations;

namespace Comercio.Api.Models.Requests;

public sealed class ProductSearchRequest
{
    public string? Q { get; set; }

    [Range(1, long.MaxValue)]
    public long? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public string? SortBy { get; set; }

    public string SortDirection { get; set; } = "none";
}
