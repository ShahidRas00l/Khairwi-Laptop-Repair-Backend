using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.Delete;

public class DeleteApplicationApkCommandHandler(IUnitOfWork unitOfWork) 
    : IRequestHandler<DeleteApplicationApkCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(DeleteApplicationApkCommand request, CancellationToken cancellationToken)
    {
        var apk = await unitOfWork.ApplicationApkRepository.GetByIdAsync(request.ApkId);
        if (apk == null)
            return OperationResult<bool>.FailureResult("APK not found");

        await unitOfWork.ApplicationApkRepository.DeleteAsync(apk);
        return OperationResult<bool>.SuccessResult(true);
    }
}
