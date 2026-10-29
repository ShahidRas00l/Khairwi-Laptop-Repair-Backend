using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Mediator;

namespace Advertisement.Application.Features.PortalContent;

// ---------- Sections ----------

public record SavePortalSectionCommand(
    int Id,
    string Title,
    PortalSectionType Type,
    int? CategoryId,
    int? BrandId,
    decimal? MinPrice,
    decimal? MaxPrice,
    int MaxItems,
    int SortOrder,
    bool IsActive
) : IRequest<OperationResult<bool>>;

public record DeletePortalSectionCommand(int Id) : IRequest<OperationResult<bool>>;

public class SavePortalSectionCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<SavePortalSectionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SavePortalSectionCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return OperationResult<bool>.FailureResult("Title is required");

        if (request.Type == PortalSectionType.Category && !request.CategoryId.HasValue)
            return OperationResult<bool>.FailureResult("Category is required for a category section");

        if (request.Type == PortalSectionType.Brand && !request.BrandId.HasValue)
            return OperationResult<bool>.FailureResult("Brand is required for a brand section");

        PortalSection section;
        var isNew = request.Id <= 0;
        if (isNew)
        {
            section = new PortalSection { StoreId = identityService.GetStoreId() ?? 0 };
        }
        else
        {
            section = await unitOfWork.PortalContentRepository.GetSectionByIdAsync(request.Id);
            if (section is null)
                return OperationResult<bool>.NotFoundResult("Section not found");
        }

        section.Title = request.Title;
        section.Type = request.Type;
        section.CategoryId = request.Type == PortalSectionType.Category ? request.CategoryId : null;
        section.BrandId = request.Type == PortalSectionType.Brand ? request.BrandId : null;
        section.MinPrice = request.Type == PortalSectionType.PriceRange ? request.MinPrice : null;
        section.MaxPrice = request.Type == PortalSectionType.PriceRange ? request.MaxPrice : null;
        section.MaxItems = request.MaxItems <= 0 ? 10 : request.MaxItems;
        section.SortOrder = request.SortOrder;
        section.IsActive = request.IsActive;
        section.ModifiedDate = DateTime.UtcNow;

        if (isNew)
            await unitOfWork.PortalContentRepository.AddSectionAsync(section);
        else
            await unitOfWork.PortalContentRepository.UpdateSectionAsync(section);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

public class DeletePortalSectionCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePortalSectionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeletePortalSectionCommand request, CancellationToken cancellationToken)
    {
        var section = await unitOfWork.PortalContentRepository.GetSectionByIdAsync(request.Id);
        if (section is null)
            return OperationResult<bool>.NotFoundResult("Section not found");

        await unitOfWork.PortalContentRepository.DeleteSectionAsync(section);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

// ---------- Testimonials ----------

public record SaveTestimonialCommand(
    int Id,
    string Title,
    string VideoUrl,
    string? ThumbnailUrl,
    int SortOrder,
    bool IsActive
) : IRequest<OperationResult<bool>>;

public record DeleteTestimonialCommand(int Id) : IRequest<OperationResult<bool>>;

public class SaveTestimonialCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<SaveTestimonialCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SaveTestimonialCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.VideoUrl))
            return OperationResult<bool>.FailureResult("Video URL is required");

        Testimonial testimonial;
        var isNew = request.Id <= 0;
        if (isNew)
        {
            testimonial = new Testimonial { StoreId = identityService.GetStoreId() ?? 0 };
        }
        else
        {
            testimonial = await unitOfWork.PortalContentRepository.GetTestimonialByIdAsync(request.Id);
            if (testimonial is null)
                return OperationResult<bool>.NotFoundResult("Testimonial not found");
        }

        testimonial.Title = request.Title;
        testimonial.VideoUrl = request.VideoUrl;
        testimonial.ThumbnailUrl = request.ThumbnailUrl;
        testimonial.SortOrder = request.SortOrder;
        testimonial.IsActive = request.IsActive;
        testimonial.ModifiedDate = DateTime.UtcNow;

        if (isNew)
            await unitOfWork.PortalContentRepository.AddTestimonialAsync(testimonial);
        else
            await unitOfWork.PortalContentRepository.UpdateTestimonialAsync(testimonial);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

public class DeleteTestimonialCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTestimonialCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteTestimonialCommand request, CancellationToken cancellationToken)
    {
        var testimonial = await unitOfWork.PortalContentRepository.GetTestimonialByIdAsync(request.Id);
        if (testimonial is null)
            return OperationResult<bool>.NotFoundResult("Testimonial not found");

        await unitOfWork.PortalContentRepository.DeleteTestimonialAsync(testimonial);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

// ---------- FAQs ----------

public record SaveFaqCommand(
    int Id,
    string Question,
    string Answer,
    int SortOrder,
    bool IsActive
) : IRequest<OperationResult<bool>>;

public record DeleteFaqCommand(int Id) : IRequest<OperationResult<bool>>;

public class SaveFaqCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<SaveFaqCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SaveFaqCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question) || string.IsNullOrWhiteSpace(request.Answer))
            return OperationResult<bool>.FailureResult("Question and answer are required");

        Faq faq;
        var isNew = request.Id <= 0;
        if (isNew)
        {
            faq = new Faq { StoreId = identityService.GetStoreId() ?? 0 };
        }
        else
        {
            faq = await unitOfWork.PortalContentRepository.GetFaqByIdAsync(request.Id);
            if (faq is null)
                return OperationResult<bool>.NotFoundResult("FAQ not found");
        }

        faq.Question = request.Question;
        faq.Answer = request.Answer;
        faq.SortOrder = request.SortOrder;
        faq.IsActive = request.IsActive;
        faq.ModifiedDate = DateTime.UtcNow;

        if (isNew)
            await unitOfWork.PortalContentRepository.AddFaqAsync(faq);
        else
            await unitOfWork.PortalContentRepository.UpdateFaqAsync(faq);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

public class DeleteFaqCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteFaqCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteFaqCommand request, CancellationToken cancellationToken)
    {
        var faq = await unitOfWork.PortalContentRepository.GetFaqByIdAsync(request.Id);
        if (faq is null)
            return OperationResult<bool>.NotFoundResult("FAQ not found");

        await unitOfWork.PortalContentRepository.DeleteFaqAsync(faq);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

// ---------- Blogs ----------

public record SaveBlogPostCommand(
    int Id,
    string Title,
    string? Slug,
    string? ImageUrl,
    string Content,
    bool IsPublished
) : IRequest<OperationResult<bool>>;

public record DeleteBlogPostCommand(int Id) : IRequest<OperationResult<bool>>;

public class SaveBlogPostCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<SaveBlogPostCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(SaveBlogPostCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
            return OperationResult<bool>.FailureResult("Title and content are required");

        BlogPost post;
        var isNew = request.Id <= 0;
        if (isNew)
        {
            post = new BlogPost { StoreId = identityService.GetStoreId() ?? 0 };
        }
        else
        {
            post = await unitOfWork.PortalContentRepository.GetBlogPostByIdAsync(request.Id);
            if (post is null)
                return OperationResult<bool>.NotFoundResult("Blog post not found");
        }

        post.Title = request.Title;
        post.Slug = string.IsNullOrWhiteSpace(request.Slug)
            ? Slugify(request.Title)
            : Slugify(request.Slug);
        post.ImageUrl = request.ImageUrl;
        post.Content = request.Content;
        post.IsPublished = request.IsPublished;
        post.ModifiedDate = DateTime.UtcNow;

        if (isNew)
            await unitOfWork.PortalContentRepository.AddBlogPostAsync(post);
        else
            await unitOfWork.PortalContentRepository.UpdateBlogPostAsync(post);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }

    private static string Slugify(string value) =>
        string.Concat(value.Trim().ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-'))
            .Trim('-');
}

public class DeleteBlogPostCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBlogPostCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteBlogPostCommand request, CancellationToken cancellationToken)
    {
        var post = await unitOfWork.PortalContentRepository.GetBlogPostByIdAsync(request.Id);
        if (post is null)
            return OperationResult<bool>.NotFoundResult("Blog post not found");

        await unitOfWork.PortalContentRepository.DeleteBlogPostAsync(post);
        await unitOfWork.CommitAsync();

        return OperationResult<bool>.SuccessResult(true);
    }
}

// ---------- Admin list queries ----------

public record PortalSectionsListQuery : IRequest<OperationResult<List<PortalSectionResponse>>>;

public record TestimonialsListQuery : IRequest<OperationResult<List<TestimonialResponse>>>;

public record FaqsListQuery : IRequest<OperationResult<List<FaqResponse>>>;

public record BlogPostsListQuery : IRequest<OperationResult<List<BlogPostResponse>>>;

public class PortalContentListsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<PortalSectionsListQuery, OperationResult<List<PortalSectionResponse>>>,
      IRequestHandler<TestimonialsListQuery, OperationResult<List<TestimonialResponse>>>,
      IRequestHandler<FaqsListQuery, OperationResult<List<FaqResponse>>>,
      IRequestHandler<BlogPostsListQuery, OperationResult<List<BlogPostResponse>>>
{
    private int StoreId => identityService.GetStoreId() ?? 0;

    public async ValueTask<OperationResult<List<PortalSectionResponse>>> Handle(PortalSectionsListQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.PortalContentRepository.GetSectionsAsync(StoreId);
        return OperationResult<List<PortalSectionResponse>>.SuccessResult(
            items.Select(s => new PortalSectionResponse(
                s.Id, s.Title, (int)s.Type, s.CategoryId, s.BrandId,
                s.MinPrice, s.MaxPrice, s.MaxItems, s.SortOrder, s.IsActive)).ToList());
    }

    public async ValueTask<OperationResult<List<TestimonialResponse>>> Handle(TestimonialsListQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.PortalContentRepository.GetTestimonialsAsync(StoreId);
        return OperationResult<List<TestimonialResponse>>.SuccessResult(
            items.Select(t => new TestimonialResponse(
                t.Id, t.Title, t.VideoUrl, t.ThumbnailUrl, t.SortOrder, t.IsActive)).ToList());
    }

    public async ValueTask<OperationResult<List<FaqResponse>>> Handle(FaqsListQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.PortalContentRepository.GetFaqsAsync(StoreId);
        return OperationResult<List<FaqResponse>>.SuccessResult(
            items.Select(f => new FaqResponse(
                f.Id, f.Question, f.Answer, f.SortOrder, f.IsActive)).ToList());
    }

    public async ValueTask<OperationResult<List<BlogPostResponse>>> Handle(BlogPostsListQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.PortalContentRepository.GetBlogPostsAsync(StoreId);
        return OperationResult<List<BlogPostResponse>>.SuccessResult(
            items.Select(b => new BlogPostResponse(
                b.Id, b.Title, b.Slug, b.ImageUrl, b.Content, b.IsPublished, b.CreatedTime)).ToList());
    }
}
