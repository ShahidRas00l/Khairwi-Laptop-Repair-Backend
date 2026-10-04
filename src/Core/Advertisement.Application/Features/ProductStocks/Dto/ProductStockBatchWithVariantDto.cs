namespace Advertisement.Application.Features.ProductStocks.Dto;

public record ProductStockBatchWithVariantDto
{
    public int Id { get; set; }
    public int? VariantId { get; set; }
    public string? ModelName { get; set; }
    public string? ColorName { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime PurchasedDate { get; set; }
    public decimal PurchasedPrice { get; set; }
    public int Quantity { get; set; }
    public int RemainingQuantity { get; set; }
    public bool IsActive => RemainingQuantity > 0;
}
