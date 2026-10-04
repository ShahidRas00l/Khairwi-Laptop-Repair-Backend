using Advertisement.Application.Features.Customers.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Customers.Mapping;

public class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerResponse>();
    }
}
