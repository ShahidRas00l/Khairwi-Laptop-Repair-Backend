using Advertisement.Application.Features.CustomerDevices.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.CustomerDevices.Mapping;

public class CustomerDeviceMappingProfile : Profile
{
    public CustomerDeviceMappingProfile()
    {
        CreateMap<CustomerDevice, CustomerDeviceResponse>()
            .ForMember(d => d.Number, opt => opt.MapFrom(s => s.Number))
            .ForMember(d => d.PriorityText, opt => opt.MapFrom(s => s.Priority.ToString()))
            .ForMember(d => d.StatusText, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.DeviceTypeText, opt => opt.MapFrom(s => s.DeviceType.ToString()))
            .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.Customer.Name))
            .ForMember(d => d.CustomerPhone, opt => opt.MapFrom(s => s.Customer.PhoneNumber));
    }
}
