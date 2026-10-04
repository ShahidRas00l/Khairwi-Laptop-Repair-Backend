using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.Delete;

public record DeleteApplicationApkCommand(int ApkId) : IRequest<OperationResult<bool>>;
