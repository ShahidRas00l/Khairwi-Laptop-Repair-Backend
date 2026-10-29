using Advertisement.Application.Features.PortalContent;
using Advertisement.WebFramework.BaseController;
using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Advertisement.Web.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/PortalContent")]
public class PortalContentController(ISender sender) : BaseController
{
    // ---------- Sections ----------

    [HttpGet("Sections")]
    public async Task<IActionResult> Sections()
    {
        var result = await sender.Send(new PortalSectionsListQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Sections")]
    public async Task<IActionResult> SaveSection(SavePortalSectionCommand request)
    {
        var result = await sender.Send(request);
        return base.OperationResult(result);
    }

    [HttpDelete("Sections/{id}")]
    public async Task<IActionResult> DeleteSection(int id)
    {
        var result = await sender.Send(new DeletePortalSectionCommand(id));
        return base.OperationResult(result);
    }

    // ---------- Testimonials ----------

    [HttpGet("Testimonials")]
    public async Task<IActionResult> Testimonials()
    {
        var result = await sender.Send(new TestimonialsListQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Testimonials")]
    public async Task<IActionResult> SaveTestimonial(SaveTestimonialCommand request)
    {
        var result = await sender.Send(request);
        return base.OperationResult(result);
    }

    [HttpDelete("Testimonials/{id}")]
    public async Task<IActionResult> DeleteTestimonial(int id)
    {
        var result = await sender.Send(new DeleteTestimonialCommand(id));
        return base.OperationResult(result);
    }

    // ---------- FAQs ----------

    [HttpGet("Faqs")]
    public async Task<IActionResult> Faqs()
    {
        var result = await sender.Send(new FaqsListQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Faqs")]
    public async Task<IActionResult> SaveFaq(SaveFaqCommand request)
    {
        var result = await sender.Send(request);
        return base.OperationResult(result);
    }

    [HttpDelete("Faqs/{id}")]
    public async Task<IActionResult> DeleteFaq(int id)
    {
        var result = await sender.Send(new DeleteFaqCommand(id));
        return base.OperationResult(result);
    }

    // ---------- Blogs ----------

    [HttpGet("Blogs")]
    public async Task<IActionResult> Blogs()
    {
        var result = await sender.Send(new BlogPostsListQuery());
        return base.OperationResult(result);
    }

    [HttpPost("Blogs")]
    public async Task<IActionResult> SaveBlog(SaveBlogPostCommand request)
    {
        var result = await sender.Send(request);
        return base.OperationResult(result);
    }

    [HttpDelete("Blogs/{id}")]
    public async Task<IActionResult> DeleteBlog(int id)
    {
        var result = await sender.Send(new DeleteBlogPostCommand(id));
        return base.OperationResult(result);
    }
}
