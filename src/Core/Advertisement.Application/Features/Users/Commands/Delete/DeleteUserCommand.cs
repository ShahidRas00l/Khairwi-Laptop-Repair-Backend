using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.Delete;

public record DeleteUserCommand(int UserId) : IRequest<OperationResult<bool>>;