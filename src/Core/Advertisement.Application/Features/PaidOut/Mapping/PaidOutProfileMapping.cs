using Advertisement.Application.Features.PaidOut.Dto;
using AutoMapper;

namespace Advertisement.Application.Features.PaidOut.Mapping;

public class PaidOutProfileMapping : Profile
{
    public PaidOutProfileMapping()
    {
        CreateMap<Domain.Entities.PaidOut, PaidOutResponse>();
    }
}
