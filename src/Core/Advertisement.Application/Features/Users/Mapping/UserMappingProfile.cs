using Advertisement.Application.Features.Users.Dto;
using Advertisement.Domain.Entities.User;
using AutoMapper;

namespace Advertisement.Application.Features.Users.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserResponse>()
            .ForMember(d => d.RoleName, ex => ex.MapFrom(s => s.UserRoles.FirstOrDefault().Role.DisplayName))
            .ForMember(d => d.RoleId, ex => ex.MapFrom(s => s.UserRoles.FirstOrDefault().Role.Id));
    }
}
