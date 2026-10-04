using Advertisement.Domain.Common;

namespace Advertisement.Domain.Entities.User
{
    public class UserFcmToken : BaseEntity<int>
    {
        public string Token { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
