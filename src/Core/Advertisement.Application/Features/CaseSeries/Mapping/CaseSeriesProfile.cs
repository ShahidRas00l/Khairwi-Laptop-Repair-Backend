using AutoMapper;

namespace Advertisement.Application.Features.CaseSeries.Mapping;

public class CaseSeriesProfile : Profile
{
    public CaseSeriesProfile()
    {
        CreateMap<Domain.Entities.CaseSeries, Dtos.CaseSeriesResponse>()
             .ForMember(b => b.Items, ex => ex.MapFrom(s => s.Products.Count(p => p.DeletedTime == null)));
    }
}
