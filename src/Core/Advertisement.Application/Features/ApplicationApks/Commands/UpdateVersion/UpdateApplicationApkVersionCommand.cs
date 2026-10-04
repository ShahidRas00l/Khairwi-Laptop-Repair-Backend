using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.UpdateVersion;

public record UpdateApplicationApkVersionCommand(
    UpdateApplicationApkVersionDto Dto
) : IRequest<OperationResult<bool>>;
