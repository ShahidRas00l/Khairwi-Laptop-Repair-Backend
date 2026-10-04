using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Application.Features.ApplicationApks.Commands.Upload;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Commands.Upload;

public class UploadApplicationApkCommandHandler(IUnitOfWork unitOfWork, IFileService fileService) 
    : IRequestHandler<UploadApplicationApkCommand, OperationResult<int>>
{
    public async ValueTask<OperationResult<int>> Handle(UploadApplicationApkCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.ApkFile is null || request.Dto.ApkFile.Length == 0)
            return OperationResult<int>.FailureResult("APK file is required");

        // Validate file extension
        var allowedExtensions = new[] { ".apk" };
        var fileExtension = Path.GetExtension(request.Dto.ApkFile.FileName).ToLower();
        if (!allowedExtensions.Any(ext => ext.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
            return OperationResult<int>.FailureResult("Only .apk files are allowed");

        // Upload file to VPS storage
        var (success, message, url) = await fileService.UploadFileAsync(request.Dto.ApkFile, "apks");
        if (!success)
            return OperationResult<int>.FailureResult(message);

        // Create APK entity with uploaded file URL
        var apk = new ApplicationApk
        {
            AppName = request.Dto.AppName,
            VersionCode = request.Dto.VersionCode,
            VersionName = request.Dto.VersionName,
            Url = url,
            ReleaseNotes = request.Dto.ReleaseNotes,
            ReleasedDate = DateTime.UtcNow,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.ApplicationApkRepository.CreateAsync(apk);
        return OperationResult<int>.SuccessResult(apk.Id);
    }
}
