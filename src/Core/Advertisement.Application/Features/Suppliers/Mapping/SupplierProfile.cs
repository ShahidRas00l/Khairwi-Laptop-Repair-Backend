using Advertisement.Application.Features.Suppliers.Commands.Create;
using Advertisement.Application.Features.Suppliers.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Suppliers.Mapping;

public class SupplierProfile : Profile
{
    public SupplierProfile()
    {
        CreateMap<CreateSupplierCommand, Supplier>();

        CreateMap<Supplier, SupplierResponse>();

        CreateMap<Supplier, TopSupplierResponse>()
            .ForMember(d => d.TotalProducts, ex => ex.MapFrom(src => src.Products.Count()));
    }
}
