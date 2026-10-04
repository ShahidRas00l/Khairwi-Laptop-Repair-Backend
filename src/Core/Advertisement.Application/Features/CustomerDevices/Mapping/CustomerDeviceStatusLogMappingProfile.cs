using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.CustomerDevices.Mapping;

public class CustomerDeviceStatusLogMappingProfile : Profile
{
    public CustomerDeviceStatusLogMappingProfile()
    {
        CreateMap<CustomerDeviceStatusLog, CustomerDeviceStatusLogResponse>()
            .ForMember(d => d.OldStatusText, opt => opt.MapFrom(s => s.OldStatus.ToString()))
            .ForMember(d => d.NewStatusText, opt => opt.MapFrom(s => s.NewStatus.ToString()));
    }
}
