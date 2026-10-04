using Advertisement.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace Advertisement.Domain.Entities.User;

public class User : IdentityUser<int>, IEntity
{
    public User()
    {
        this.GeneratedCode = Guid.NewGuid().ToString()[..8];
    }
    public string FullName { get; set; }
    public string Notes { get; set; } // description
    public string Image { get; set; } //profile picture
    public int Status { get; set; } // 1-Active 2-InActive
    public DateTime? DeletedTime { get; set; }
    public int? DeletedBy { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime? JoinedAt { get; set; }
    public string GeneratedCode { get; set; }
    public int? StoreId { get; set; }
    public string PinCode { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; }
    public ICollection<UserLogin> Logins { get; set; }
    public ICollection<UserClaim> Claims { get; set; }
    public ICollection<UserToken> Tokens { get; set; }
    public ICollection<UserRefreshToken> UserRefreshTokens { get; set; }
    public ICollection<UserFcmToken> UserFcmTokens { get; set; }
    public ICollection<Order> Orders { get; set; }
    public ICollection<UserPermission> UserPermissions { get; set; }

}