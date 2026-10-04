using Advertisement.Application.Features.Brands.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Brands.Mapping;

public class BrandProfile : Profile
{
    public BrandProfile()
    {
        CreateMap<Brand, BrandResponse>()
            .ForMember(b => b.Items, ex => ex.MapFrom(s => s.Products.Count()));
    }
}
