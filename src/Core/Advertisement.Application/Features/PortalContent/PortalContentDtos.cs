using Advertisement.Application.Features.Products.Dto;

namespace Advertisement.Application.Features.PortalContent;

public record PortalSectionResponse(
    int Id,
    string Title,
    int Type,
    int? CategoryId,
    int? BrandId,
    decimal? MinPrice,
    decimal? MaxPrice,
    int MaxItems,
    int SortOrder,
    bool IsActive
);

public record TestimonialResponse(
    int Id,
    string Title,
    string VideoUrl,
    string? ThumbnailUrl,
    int SortOrder,
    bool IsActive
);

public record FaqResponse(
    int Id,
    string Question,
    string Answer,
    int SortOrder,
    bool IsActive
);

public record BlogPostResponse(
    int Id,
    string Title,
    string Slug,
    string? ImageUrl,
    string Content,
    bool IsPublished,
    DateTime CreatedTime
);

public record PortalStoreInfo(
    string Name,
    string Address,
    string? Phone,
    string? WhatsAppNumber,
    string? StoreHours
);

public record PortalMenuCategory(int Id, string Name, int MainCategory);

public record PortalMenuBrand(int Id, string Name);

public record PortalHomeSection(
    int Id,
    string Title,
    int Type,
    List<ProductResponse> Products
);

public record PortalHomeResponse(
    PortalStoreInfo Store,
    List<PortalMenuCategory> Categories,
    List<PortalMenuBrand> Brands,
    List<PortalHomeSection> Sections,
    List<TestimonialResponse> Testimonials,
    List<FaqResponse> Faqs,
    List<BlogPostResponse> Blogs,
    List<int> HotSellingProductIds
);
