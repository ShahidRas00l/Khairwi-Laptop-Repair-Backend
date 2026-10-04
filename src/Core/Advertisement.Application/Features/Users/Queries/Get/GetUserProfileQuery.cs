using Advertisement.Application.Features.Users.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Queries.Get
{
    public record GetUserProfileQuery : IRequest<OperationResult<UserResponse>>
    {
    }
}
