using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.ApplicationApks.Dto;
using Mediator;

namespace Advertisement.Application.Features.ApplicationApks.Queries.CheckUpdate;

public class CheckUpdateQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CheckUpdateQuery, CheckUpdateResponse>
{
    public async ValueTask<CheckUpdateResponse> Handle(CheckUpdateQuery request, CancellationToken cancellationToken)
    {
        var latestApk = await unitOfWork.ApplicationApkRepository.GetLatestActiveApkAsync();

        if (latestApk == null)
        {
            return new CheckUpdateResponse
            {
                UpdateAvailable = false
            };
        }

        var updateAvailable = latestApk.VersionCode > request.CurrentVersionCode;

        return new CheckUpdateResponse
        {
            UpdateAvailable = updateAvailable,
            LatestVersionCode = updateAvailable ? latestApk.VersionCode : null,
            LatestVersionName = updateAvailable ? latestApk.VersionName : null,
            DownloadUrl = updateAvailable ? latestApk.Url : null,
            ReleaseNotes = updateAvailable ? latestApk.ReleaseNotes : null
        };
    }
}
