using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities;

public class ProductStock : BaseEntity<int>
{
    public int ProductId { get; set; }
    public int? VariantId { get; set; } // Optional FK to ProductVariant
    public string? InvoiceNumber { get; set; }
    public DateTime PurchasedDate { get; set; }
    public decimal PurchasedPrice { get; set; }
    public int Quantity { get; set; }
    public int RemainingQuantity { get; set; }

    public Product Product { get; set; }
    public ProductVariant? Variant { get; set; }
}
