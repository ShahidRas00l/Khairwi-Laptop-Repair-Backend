using AutoMapper;

namespace Advertisement.Application.Features.CaseType.Mapping;

public class CaseTypeProfile : Profile
{
    public CaseTypeProfile()
    {
        CreateMap<Domain.Entities.CaseType, Dtos.CaseTypeResponse>()
            .ForMember(b => b.Items, ex => ex.MapFrom(s => s.Products.Count(p => p.DeletedTime == null)));
    }
}
