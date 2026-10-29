#nullable enable
using Advertisement.Domain.Entities;

namespace Advertisement.Application.Features.Products.Dto;

public record ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ModelNumber { get; set; } = default!;
    public string? InvoiceNumber { get; set; }
    public string? Description { get; set; } = string.Empty;
    public decimal PurchasedPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal? Profit { get; set; }
    public decimal? Discount { get; set; }
    public string? Imei1 { get; set; }
    public string? Imei2 { get; set; }
    public string? Ram { get; set; }
    public string? StorageCapacity { get; set; }
    public string? Warranty { get; set; }
    public string? Color { get; set; }
    public int Status { get; set; } // 1-Active 2-InActive
    public bool IsDefault { get; set; }
    public bool IsTrending { get; set; }
    public int SortNumber { get; set; }
    public int Stock { get; set; }
    public int? SupplierId { get; set; }
    public string? Image { get; set; }
    public string? SupplierName { get; set; } = null!;
    public int BrandId { get; set; }
    public string BrandName { get; set; } = null!;
    public int CategoryId { get; set; }
    public MainCategory MainCategory { get; set; }
    public string CategoryName { get; set; } = null!;
   
    public int? CaseSeriesId { get; set; }
    public int? CaseTypeId { get; set; }
    public string CaseTypeName { get; set; } = default!;
    public string CaseSeriesName { get; set; } = default!;
    public DateTime? ModifiedDate { get; set; }
    // Stock batch information for pricing visibility
    public List<ProductStockBatchDto> StockBatches { get; set; } = [];

    // Active batch pricing information (for non-serialized items)
    public ProductStockBatchDto? ActiveBatch { get; set; }

    // Has active stock batches
    public bool HasActiveBatches => StockBatches.Any(b => b.IsActive);
}
