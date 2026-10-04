using Advertisement.Application.Features.Colors.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Colors.Mapping;

public class ColorMappingProfile : Profile
{
    public ColorMappingProfile()
    {
        CreateMap<Color, ColorDto>();
        CreateMap<CreateColorDto, Color>();
        CreateMap<UpdateColorDto, Color>();
    }
}
