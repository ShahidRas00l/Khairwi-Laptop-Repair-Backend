namespace Advertisement.Application.Features.Transactions.Dto;

public record ProductStockDto
{
    public int ProductId { get; set; }
    public int? VariantId { get; set; } // Optional FK to ProductVariant
    public DateTime PurchasedDate { get; set; }
    public decimal PurchasedPrice { get; set; }
    public int Quantity { get; set; }
}
