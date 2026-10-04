using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.UpdateVersion;

public class UpdateApplicationApkVersionCommandHandler(IUnitOfWork unitOfWork) 
    : IRequestHandler<UpdateApplicationApkVersionCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateApplicationApkVersionCommand request, CancellationToken cancellationToken)
    {
        var apk = await unitOfWork.ApplicationApkRepository.GetByIdAsync(request.Dto.Id);
        if (apk == null)
            return OperationResult<bool>.FailureResult("APK not found");

        apk.VersionName = request.Dto.VersionName;
        apk.ReleaseNotes = request.Dto.ReleaseNotes;
        apk.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.ApplicationApkRepository.UpdateAsync(apk);
        return OperationResult<bool>.SuccessResult(true);
    }
}
