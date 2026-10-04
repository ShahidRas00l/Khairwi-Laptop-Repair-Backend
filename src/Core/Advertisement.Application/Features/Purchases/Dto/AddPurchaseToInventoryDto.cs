#nullable enable

namespace Advertisement.Application.Features.Purchases.Dto;

public record AddPurchaseToInventoryDto(
    int PurchaseId,
    decimal SalePrice,
    int? BrandId = null
);
