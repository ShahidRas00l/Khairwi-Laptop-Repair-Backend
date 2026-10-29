using Advertisement.Application.Contracts.Persistence;
using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Advertisement.Infrastructure.Persistence.Repositories;

public class PortalContentRepository(ApplicationDbContext db) : IPortalContentRepository
{
    public async Task<List<PortalSection>> GetSectionsAsync(int storeId) =>
        await db.PortalSections
            .Where(s => s.DeletedTime == null && (s.StoreId == storeId || s.StoreId == 0))
            .OrderBy(s => s.SortOrder)
            .ToListAsync();

    public async Task<PortalSection?> GetSectionByIdAsync(int id) =>
        await db.PortalSections.FirstOrDefaultAsync(s => s.Id == id && s.DeletedTime == null);

    public async Task AddSectionAsync(PortalSection section) =>
        await db.PortalSections.AddAsync(section);

    public Task UpdateSectionAsync(PortalSection section)
    {
        db.PortalSections.Update(section);
        return Task.CompletedTask;
    }

    public Task DeleteSectionAsync(PortalSection section)
    {
        section.DeletedTime = DateTime.UtcNow;
        db.PortalSections.Update(section);
        return Task.CompletedTask;
    }

    public async Task<List<Testimonial>> GetTestimonialsAsync(int storeId) =>
        await db.Testimonials
            .Where(t => t.DeletedTime == null && (t.StoreId == storeId || t.StoreId == 0))
            .OrderBy(t => t.SortOrder)
            .ToListAsync();

    public async Task<Testimonial?> GetTestimonialByIdAsync(int id) =>
        await db.Testimonials.FirstOrDefaultAsync(t => t.Id == id && t.DeletedTime == null);

    public async Task AddTestimonialAsync(Testimonial testimonial) =>
        await db.Testimonials.AddAsync(testimonial);

    public Task UpdateTestimonialAsync(Testimonial testimonial)
    {
        db.Testimonials.Update(testimonial);
        return Task.CompletedTask;
    }

    public Task DeleteTestimonialAsync(Testimonial testimonial)
    {
        testimonial.DeletedTime = DateTime.UtcNow;
        db.Testimonials.Update(testimonial);
        return Task.CompletedTask;
    }

    public async Task<List<Faq>> GetFaqsAsync(int storeId) =>
        await db.Faqs
            .Where(f => f.DeletedTime == null && (f.StoreId == storeId || f.StoreId == 0))
            .OrderBy(f => f.SortOrder)
            .ToListAsync();

    public async Task<Faq?> GetFaqByIdAsync(int id) =>
        await db.Faqs.FirstOrDefaultAsync(f => f.Id == id && f.DeletedTime == null);

    public async Task AddFaqAsync(Faq faq) =>
        await db.Faqs.AddAsync(faq);

    public Task UpdateFaqAsync(Faq faq)
    {
        db.Faqs.Update(faq);
        return Task.CompletedTask;
    }

    public Task DeleteFaqAsync(Faq faq)
    {
        faq.DeletedTime = DateTime.UtcNow;
        db.Faqs.Update(faq);
        return Task.CompletedTask;
    }

    public async Task<List<BlogPost>> GetBlogPostsAsync(int storeId) =>
        await db.BlogPosts
            .Where(b => b.DeletedTime == null && (b.StoreId == storeId || b.StoreId == 0))
            .OrderByDescending(b => b.CreatedTime)
            .ToListAsync();

    public async Task<BlogPost?> GetBlogPostByIdAsync(int id) =>
        await db.BlogPosts.FirstOrDefaultAsync(b => b.Id == id && b.DeletedTime == null);

    public async Task<BlogPost?> GetBlogPostBySlugAsync(string slug, int storeId) =>
        await db.BlogPosts.FirstOrDefaultAsync(b => b.Slug == slug && b.IsPublished && b.DeletedTime == null && (b.StoreId == storeId || b.StoreId == 0));

    public async Task AddBlogPostAsync(BlogPost blogPost) =>
        await db.BlogPosts.AddAsync(blogPost);

    public Task UpdateBlogPostAsync(BlogPost blogPost)
    {
        db.BlogPosts.Update(blogPost);
        return Task.CompletedTask;
    }

    public Task DeleteBlogPostAsync(BlogPost blogPost)
    {
        blogPost.DeletedTime = DateTime.UtcNow;
        db.BlogPosts.Update(blogPost);
        return Task.CompletedTask;
    }

    public async Task<List<int>> GetHotSellingProductIdsAsync(int storeId, int top) =>
        await db.OrderItems
            .Where(i => i.Invoice.Status == 1 && i.Invoice.DeletedTime == null && i.Invoice.StoreId == storeId)
            .GroupBy(i => i.ProductId)
            .OrderByDescending(g => g.Sum(x => x.Quantity))
            .Take(top)
            .Select(g => g.Key)
            .ToListAsync();
}
