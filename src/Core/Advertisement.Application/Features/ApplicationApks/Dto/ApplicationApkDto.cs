using Microsoft.AspNetCore.Http;

namespace Advertisement.Application.Features.ApplicationApks.Dto;

public record ApplicationApkDto
{
    public int Id { get; set; }
    public string AppName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? ReleaseNotes { get; set; }
    public DateTime ReleasedDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public record CreateApplicationApkDto
{
    public string AppName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public string? ReleaseNotes { get; set; }
    public IFormFile? ApkFile { get; set; }
}

public record UpdateApplicationApkVersionDto
{
    public int Id { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public string? ReleaseNotes { get; set; }
}

public record CheckUpdateRequest
{
    public int CurrentVersionCode { get; set; }
}

public record CheckUpdateResponse
{
    public bool UpdateAvailable { get; set; }
    public int? LatestVersionCode { get; set; }
    public string? LatestVersionName { get; set; }
    public string? DownloadUrl { get; set; }
    public string? ReleaseNotes { get; set; }
}

public record ApplicationApkListResponse
{
    public int Id { get; set; }
    public string AppName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public DateTime ReleasedDate { get; set; }
    public bool IsActive { get; set; }
}
