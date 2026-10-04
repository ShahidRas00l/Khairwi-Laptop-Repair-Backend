using Advertisement.Application.Features.Returns.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Returns.Mapping;

public class ReturnsMappingProfile : Profile
{
    public ReturnsMappingProfile()
    {
        CreateMap<Return, ReturnsListResponse>()
            .ForMember(dest => dest.OrderNumber, opt => opt.MapFrom(src => src.Order.Number))
            .ForMember(dest => dest.ReturnedByName, opt => opt.MapFrom(src => src.ReturnedBy.FullName));
    }
}
