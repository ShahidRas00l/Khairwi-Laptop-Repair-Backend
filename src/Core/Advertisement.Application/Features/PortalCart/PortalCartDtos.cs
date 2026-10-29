namespace Advertisement.Application.Features.PortalCart;

public record PortalCartItemResponse(
    int ProductId,
    string Name,
    string? Image,
    string? BrandName,
    string? ModelNumber,
    decimal SellingPrice,
    decimal? Discount,
    int Stock,
    int Quantity);

public record ShopFacetsResponse(List<BrandFacetResponse> Brands);

public record BrandFacetResponse(int BrandId, string BrandName, int Count);
