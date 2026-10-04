using Advertisement.Application.Features.DeviceLogs.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.DeviceLogs.Mapping;

public class DeviceLogMappingProfile : Profile
{
    public DeviceLogMappingProfile()
    {
        CreateMap<DeviceLog, DeviceLogResponse>()
            .ForMember(dest => dest.DeviceName, opt => opt.MapFrom(src => src.Device.Name ?? "N/A"))
            .ForMember(dest => dest.ActionName, opt => opt.MapFrom(src => src.Action.ToString()));
    }
}