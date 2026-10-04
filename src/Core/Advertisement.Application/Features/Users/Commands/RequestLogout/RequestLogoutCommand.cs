using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Users.Commands.RequestLogout;

public record RequestLogoutCommand(int UserId):IRequest<OperationResult<bool>>;