using System.Security.Claims;
using Advertisement.Application.Models.Jwt;
using Advertisement.Domain.Entities.User;

namespace Advertisement.Application.Contracts.Services;

public interface IJwtService
{
    Task<AccessToken> GenerateAsync(User user);
    Task<ClaimsPrincipal> GetPrincipalFromExpiredToken(string token);
    Task<AccessToken> GenerateByPhoneNumberAsync(string phoneNumber);
    Task<AccessToken> RefreshToken(Guid refreshTokenId);
}