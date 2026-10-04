namespace Advertisement.Application.Features.Purchases.Dtos;

public record WalkInPurchaseTransferLogResponse
{
    public int Id { get; set; }
    public int WalkInPurchaseId { get; set; }
    public int FromStoreId { get; set; }
    public string FromStoreName { get; set; } = string.Empty;
    public int ToStoreId { get; set; }
    public string ToStoreName { get; set; } = string.Empty;
    public string TransferredBy { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedTime { get; set; }
}
