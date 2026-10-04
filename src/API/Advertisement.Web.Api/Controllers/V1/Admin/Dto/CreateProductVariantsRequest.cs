using Advertisement.Application.Features.ProductVariants.Dto;

namespace Advertisement.Web.Api.Controllers.V1.Admin.Dto;

public record CreateProductVariantsRequest
{
    public int ProductId { get; set; }
    public List<CreateProductVariantDto> Variants { get; set; } = [];
}
