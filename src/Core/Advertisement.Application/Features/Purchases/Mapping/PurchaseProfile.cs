using Advertisement.Application.Features.Purchases.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Purchases.Mapping;

public class PurchaseProfile : Profile
{
    public PurchaseProfile()
    {
        CreateMap<CreatePurchaseDto, WalkInPurchase>();

        CreateMap<WalkInPurchase, PurchaseListResponse>()
            .ForMember(d => d.TransferredFromStoreName, opt => opt.MapFrom(src => src.TransferredFromStore != null ? src.TransferredFromStore.Name : null));
    }
}
