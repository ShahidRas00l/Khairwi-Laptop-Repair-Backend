#nullable enable
using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.Products.Dto;

public record CreateProductDto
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
    public int Stock { get; set; }
    public int? SupplierId { get; set; }
    public IFormFile? Image { get; set; }
    public int BrandId { get; set; }
    public int CategoryId { get; set; }
}

public record UpdateProductDto(int Id) : CreateProductDto
{
}