using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.ApplicationApks.Mapping;

public class ApplicationApkMappingProfile : Profile
{
    public ApplicationApkMappingProfile()
    {
        CreateMap<ApplicationApk, ApplicationApkDto>().ReverseMap();
        CreateMap<ApplicationApk, ApplicationApkListResponse>();
    }
}
