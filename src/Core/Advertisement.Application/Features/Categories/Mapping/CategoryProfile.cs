using Advertisement.Application.Features.Categories.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Categories.Mapping;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryResponse>()
            .ForMember(b => b.Items, ex => ex.MapFrom(s => s.Products.Count(p => p.DeletedTime == null)));
    }
}
