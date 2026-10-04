using Advertisement.Application.Features.ProductVariants.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.ProductVariants.Mapping;

public class ProductVariantMappingProfile : Profile
{
    public ProductVariantMappingProfile()
    {
        CreateMap<ProductVariant, ProductVariantDto>()
            .ForMember(d => d.ModelName, opt => opt.MapFrom(s => s.Model.Name))
            .ForMember(d => d.ColorName, opt => opt.MapFrom(s => s.Color.Name));
    }
}
