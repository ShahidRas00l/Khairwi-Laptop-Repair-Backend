using Advertisement.Application.Features.Transactions.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Transactions.Mapping;

public class TransactionMappingProfile : Profile
{
    public TransactionMappingProfile()
    {
        CreateMap<Transaction, TransactionResponse>()
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.Name : string.Empty));

        CreateMap<Transaction, TransactionDetailsResponse>()
            .IncludeBase<Transaction, TransactionResponse>();

        CreateMap<ProductStock, ProductStockItemResponse>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));

        CreateMap<TransactionDto, Transaction>()
            .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => (DateTime?)null));

        CreateMap<ProductStockDto, ProductStock>();
    }
}
