using Advertisement.Application.Features.ApplicationApks.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.Upload;

public record UploadApplicationApkCommand(
    CreateApplicationApkDto Dto
) : IRequest<OperationResult<int>>;
