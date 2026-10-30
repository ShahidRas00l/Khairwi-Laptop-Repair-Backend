#nullable enable
using Advertisement.Application.Common;

namespace Advertisement.Application.Features.Products.Dto;

public record ProductsPageParameters : PageParameters
{
    public int? BrandId { get; set; }

    public List<int>? BrandIds { get; set; }

    public int? CategoryId { get; set; }

    public int? MainCategory { get; set; }

    public int? Status { get; set; }

    public string? Search { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    // featured (default) | price-asc | price-desc | savings | name
    public string? SortBy { get; set; }

    public bool IsExport { get; set; } = false;
    public int? StoreId { get; set; }

    public bool IsMenu { get; set; } = false;
    
    public bool IncludeBatchInfo { get; set; } = false;
}
