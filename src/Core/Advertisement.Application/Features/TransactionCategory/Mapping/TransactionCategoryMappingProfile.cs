using Advertisement.Application.Features.TransactionCategory.Dto;
using AutoMapper;

namespace Advertisement.Application.Features.TransactionCategory.Mapping;

public class TransactionCategoryMappingProfile : Profile
{
    public TransactionCategoryMappingProfile()
    {
        CreateMap<Domain.Entities.TransactionCategory, TransactionCategoryResponse>();
    }
}
