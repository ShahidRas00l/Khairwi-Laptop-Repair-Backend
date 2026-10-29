#nullable enable
using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class Product : BaseEntity<int>
{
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
    public virtual Supplier Supplier { get; set; } = null!;
    public int? BrandId { get; set; }
    public virtual Brand Brand { get; set; } = null!;
    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;
    public int? CaseSeriesId { get; set; }
    public virtual CaseSeries? CaseSeries { get; set; }
    public int? CaseTypeId { get; set; }
    public virtual CaseType? CaseType { get; set; }
    public ICollection<ProductStock> ProductStocks { get; set; } = []; 
}
