using Advertisement.Application.Features.Users.Dto;
using System.IdentityModel.Tokens.Jwt;

namespace Advertisement.Application.Models.Jwt;

public class AccessToken(JwtSecurityToken securityToken, string refreshToken = "")
{
    public string access_token { get; set; } = new JwtSecurityTokenHandler().WriteToken(securityToken);
    public string refresh_token { get; set; } = refreshToken;
    public string token_type { get; set; } = "Bearer";
    public int expires_in { get; set; } = (int)(securityToken.ValidTo - DateTime.UtcNow).TotalSeconds;
    public UserResponse User { get; set; } = default!;

}