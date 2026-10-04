using Advertisement.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace Advertisement.Domain.Entities.User;

public class UserClaim:IdentityUserClaim<int>,IEntity
{
    public User User { get; set; }
}