using Advertisement.Application.Features.Products.Dto;
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.PortalContent;

/// <summary>
/// Storefront-safe product shape. Never expose cost, profit, IMEI, invoice numbers,
/// supplier data or stock-batch prices to public/customer callers.
/// </summary>
public record PortalProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ModelNumber { get; set; }
    public string? Description { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal? Discount { get; set; }
    public string? Ram { get; set; }
    public string? StorageCapacity { get; set; }
    public string? Warranty { get; set; }
    public string? Color { get; set; }
    public bool IsTrending { get; set; }
    public int Stock { get; set; }
    public string? Image { get; set; }
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public MainCategory MainCategory { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int? CaseSeriesId { get; set; }
    public int? CaseTypeId { get; set; }
    public string? CaseTypeName { get; set; }
    public string? CaseSeriesName { get; set; }

    public static PortalProductResponse From(ProductResponse product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        ModelNumber = product.ModelNumber,
        Description = product.Description,
        SellingPrice = product.SellingPrice,
        Discount = product.Discount,
        Ram = product.Ram,
        StorageCapacity = product.StorageCapacity,
        Warranty = product.Warranty,
        Color = product.Color,
        IsTrending = product.IsTrending,
        Stock = product.Stock,
        Image = product.Image,
        BrandId = product.BrandId,
        BrandName = product.BrandName,
        CategoryId = product.CategoryId,
        MainCategory = product.MainCategory,
        CategoryName = product.CategoryName,
        CaseSeriesId = product.CaseSeriesId,
        CaseTypeId = product.CaseTypeId,
        CaseTypeName = product.CaseTypeName,
        CaseSeriesName = product.CaseSeriesName,
    };
}
