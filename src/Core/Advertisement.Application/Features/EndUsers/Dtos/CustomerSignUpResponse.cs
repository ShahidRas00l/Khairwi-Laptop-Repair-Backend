namespace Advertisement.Application.Features.EndUsers.Dtos;

public record CustomerSignUpResponse(int UserId, int CustomerId, string FullName, string Email);
