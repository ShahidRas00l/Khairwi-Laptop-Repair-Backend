using Advertisement.Application.Features.Roles.Dto;
using Advertisement.Domain.Entities.User;
using AutoMapper;

namespace Advertisement.Application.Features.Roles.Mapping;

public class RoleMappingProfile : Profile
{
    public RoleMappingProfile()
    {
        CreateMap<Role, RoleResponse>()
            .ForMember(d => d.Name, ex => ex.MapFrom(s => s.DisplayName));
    }
}
