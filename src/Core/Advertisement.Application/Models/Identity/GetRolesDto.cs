using Advertisement.Application.Profiles;
using Advertisement.Domain.Entities.User;

namespace Advertisement.Application.Models.Identity;

public class GetRolesDto:ICreateMapper<Role>
{
    public string Id { get; set; }
    public string Name { get; set; }
}