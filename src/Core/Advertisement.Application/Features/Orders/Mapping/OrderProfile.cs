using Advertisement.Application.Features.Orders.Commands.Create;
using Advertisement.Application.Features.Orders.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Orders.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<CreateOrderCommand, Order>();

        CreateMap<CreateOrderItemDto, OrderItem>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<Order, OrderListResponse>()
            .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedTime))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items.Count()))
            .ForMember(dest => dest.PlacedByName, opt => opt.MapFrom(src => src.PlacedBy.FullName));


        CreateMap<Order, OrderDetailsResponse>()
            .ForMember(dest => dest.CreationTime, opt => opt.MapFrom(src => src.CreatedTime))
            .ForMember(dest => dest.PlacedByName, opt => opt.MapFrom(src => src.PlacedBy.FullName));


        CreateMap<OrderItem, OrderItemDto>();
    }
}