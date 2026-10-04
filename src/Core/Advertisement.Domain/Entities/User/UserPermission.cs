using Advertisement.Domain.Common;
using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities.User;

public class UserPermission : BaseEntity
{
    public int UserId { get; set; }
    public AppPermission PermissionId { get; set; }

    public User User { get; set; }
}
