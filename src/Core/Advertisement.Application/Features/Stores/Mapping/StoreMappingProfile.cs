using Advertisement.Application.Features.Stores.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Stores.Mapping;

public class StoreMappingProfile : Profile
{
    public StoreMappingProfile()
    {
        CreateMap<CreateStoreDto, Store>();

        CreateMap<Store, StoreResponse>();
    }
}
