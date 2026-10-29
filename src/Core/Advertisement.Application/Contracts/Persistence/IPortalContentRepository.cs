using Advertisement.Domain.Entities;

namespace Advertisement.Application.Contracts.Persistence;

public interface IPortalContentRepository
{
    Task<List<PortalSection>> GetSectionsAsync(int storeId);
    Task<PortalSection?> GetSectionByIdAsync(int id);
    Task AddSectionAsync(PortalSection section);
    Task UpdateSectionAsync(PortalSection section);
    Task DeleteSectionAsync(PortalSection section);

    Task<List<Testimonial>> GetTestimonialsAsync(int storeId);
    Task<Testimonial?> GetTestimonialByIdAsync(int id);
    Task AddTestimonialAsync(Testimonial testimonial);
    Task UpdateTestimonialAsync(Testimonial testimonial);
    Task DeleteTestimonialAsync(Testimonial testimonial);

    Task<List<Faq>> GetFaqsAsync(int storeId);
    Task<Faq?> GetFaqByIdAsync(int id);
    Task AddFaqAsync(Faq faq);
    Task UpdateFaqAsync(Faq faq);
    Task DeleteFaqAsync(Faq faq);

    Task<List<BlogPost>> GetBlogPostsAsync(int storeId);
    Task<BlogPost?> GetBlogPostByIdAsync(int id);
    Task<BlogPost?> GetBlogPostBySlugAsync(string slug, int storeId);
    Task AddBlogPostAsync(BlogPost blogPost);
    Task UpdateBlogPostAsync(BlogPost blogPost);
    Task DeleteBlogPostAsync(BlogPost blogPost);

    Task<List<int>> GetHotSellingProductIdsAsync(int storeId, int top);
}
