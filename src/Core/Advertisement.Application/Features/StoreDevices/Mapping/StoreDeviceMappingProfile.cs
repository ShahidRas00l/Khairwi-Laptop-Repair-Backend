using Advertisement.Application.Features.StoreDevices.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.StoreDevices.Mapping;

public class StoreDeviceMappingProfile : Profile
{
    public StoreDeviceMappingProfile()
    {
        CreateMap<StoreDevice, StoreDeviceResponse>()
            .ForMember(d => d.StoreName, opt => opt.MapFrom(s => s.Store != null ? s.Store.Name : string.Empty));
    }
}