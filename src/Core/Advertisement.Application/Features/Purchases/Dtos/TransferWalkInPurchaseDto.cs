namespace Advertisement.Application.Features.Purchases.Dtos;

public record TransferWalkInPurchaseDto(
    int WalkInPurchaseId,
    int ToStoreId,
    string? Notes = null
);
