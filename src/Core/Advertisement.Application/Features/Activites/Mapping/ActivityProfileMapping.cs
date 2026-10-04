using Advertisement.Application.Features.Activites.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Activites.Mapping;

public class ActivityProfileMapping : Profile
{
    public ActivityProfileMapping()
    {
        CreateMap<Activity, ActivityResponse>();
    }
}
