using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Products.Dto;
using Advertisement.Application.Models.Common;
using Advertisement.Application.Services;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.PortalContent;

public record PortalHomeQuery : IRequest<OperationResult<PortalHomeResponse>>;

public record PortalBlogsQuery : IRequest<OperationResult<List<BlogPostResponse>>>;

public record PortalBlogDetailsQuery(string Slug) : IRequest<OperationResult<BlogPostResponse?>>;

public class PortalHomeQueryHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalHomeQuery, OperationResult<PortalHomeResponse>>
{
    public async ValueTask<OperationResult<PortalHomeResponse>> Handle(PortalHomeQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<PortalHomeResponse>.FailureResult("No customer account found for this login");

        var storeId = identity.StoreId;

        var catalog = await unitOfWork.ProductRepository.GetAllAsync(new ProductsPageParameters
        {
            IsMenu = true,
            StoreId = storeId,
            PageNumber = 1,
            PageSize = 500,
        });

        var all = catalog.Items;

        var sections = await unitOfWork.PortalContentRepository.GetSectionsAsync(storeId);
        var sectionResponses = sections
            .Where(s => s.IsActive)
            .Select(s => new PortalHomeSection(
                s.Id,
                s.Title,
                (int)s.Type,
                ResolveProducts(s, all).Take(s.MaxItems <= 0 ? 10 : s.MaxItems).ToList()))
            .Where(s => s.Products.Count > 0)
            .ToList();

        var categories = all
            .GroupBy(p => p.CategoryId)
            .Select(g => new PortalMenuCategory(g.Key, g.First().CategoryName, (int)g.First().MainCategory))
            .OrderBy(c => c.Name)
            .ToList();

        var brands = all
            .Where(p => p.BrandId > 0)
            .GroupBy(p => p.BrandId)
            .Select(g => new PortalMenuBrand(g.Key, g.First().BrandName))
            .OrderBy(b => b.Name)
            .ToList();

        var testimonials = (await unitOfWork.PortalContentRepository.GetTestimonialsAsync(storeId))
            .Where(t => t.IsActive)
            .Select(t => new TestimonialResponse(t.Id, t.Title, t.VideoUrl, t.ThumbnailUrl, t.SortOrder, t.IsActive))
            .ToList();

        var faqs = (await unitOfWork.PortalContentRepository.GetFaqsAsync(storeId))
            .Where(f => f.IsActive)
            .Select(f => new FaqResponse(f.Id, f.Question, f.Answer, f.SortOrder, f.IsActive))
            .ToList();

        var blogs = (await unitOfWork.PortalContentRepository.GetBlogPostsAsync(storeId))
            .Where(b => b.IsPublished)
            .Take(4)
            .Select(b => new BlogPostResponse(b.Id, b.Title, b.Slug, b.ImageUrl, b.Content, b.IsPublished, b.CreatedTime))
            .ToList();

        var hotSelling = await unitOfWork.PortalContentRepository.GetHotSellingProductIdsAsync(storeId, 6);

        var store = await unitOfWork.StoreRepository.GetByIdAsync(storeId);
        var storeInfo = store is null
            ? new PortalStoreInfo(string.Empty, string.Empty, null, null, null)
            : new PortalStoreInfo(
                store.Name,
                store.Address?.Trim() ?? string.Empty,
                store.ContactPersonMobile,
                store.WhatsAppNumber,
                store.StoreHours);

        return OperationResult<PortalHomeResponse>.SuccessResult(new PortalHomeResponse(
            storeInfo,
            categories,
            brands,
            sectionResponses,
            testimonials,
            faqs,
            blogs,
            hotSelling));
    }

    private static List<ProductResponse> ResolveProducts(Domain.Entities.PortalSection section, List<ProductResponse> all) =>
        section.Type switch
        {
            PortalSectionType.Trending => all.Where(p => p.IsTrending).ToList(),
            PortalSectionType.Category when section.CategoryId.HasValue => all.Where(p => p.CategoryId == section.CategoryId.Value).ToList(),
            PortalSectionType.Brand when section.BrandId.HasValue => all.Where(p => p.BrandId == section.BrandId.Value).ToList(),
            PortalSectionType.PriceRange => all.Where(p =>
                (!section.MinPrice.HasValue || EffectivePrice(p) >= section.MinPrice.Value) &&
                (!section.MaxPrice.HasValue || EffectivePrice(p) <= section.MaxPrice.Value)).ToList(),
            _ => [],
        };

    private static decimal EffectivePrice(ProductResponse p)
    {
        var discount = p.Discount ?? 0;
        return discount > 0 ? p.SellingPrice * (1 - discount / 100m) : p.SellingPrice;
    }
}

public class PortalBlogQueriesHandler(IPortalContextService portalContext, IUnitOfWork unitOfWork)
    : IRequestHandler<PortalBlogsQuery, OperationResult<List<BlogPostResponse>>>,
      IRequestHandler<PortalBlogDetailsQuery, OperationResult<BlogPostResponse?>>
{
    public async ValueTask<OperationResult<List<BlogPostResponse>>> Handle(PortalBlogsQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<List<BlogPostResponse>>.FailureResult("No customer account found for this login");

        var posts = (await unitOfWork.PortalContentRepository.GetBlogPostsAsync(identity.StoreId))
            .Where(b => b.IsPublished)
            .Select(b => new BlogPostResponse(b.Id, b.Title, b.Slug, b.ImageUrl, b.Content, b.IsPublished, b.CreatedTime))
            .ToList();

        return OperationResult<List<BlogPostResponse>>.SuccessResult(posts);
    }

    public async ValueTask<OperationResult<BlogPostResponse?>> Handle(PortalBlogDetailsQuery request, CancellationToken cancellationToken)
    {
        var identity = await portalContext.ResolveAsync();
        if (identity is null)
            return OperationResult<BlogPostResponse?>.FailureResult("No customer account found for this login");

        var post = await unitOfWork.PortalContentRepository.GetBlogPostBySlugAsync(request.Slug, identity.StoreId);
        if (post is null)
            return OperationResult<BlogPostResponse?>.NotFoundResult("Blog post not found");

        return OperationResult<BlogPostResponse?>.SuccessResult(
            new BlogPostResponse(post.Id, post.Title, post.Slug, post.ImageUrl, post.Content, post.IsPublished, post.CreatedTime));
    }
}
