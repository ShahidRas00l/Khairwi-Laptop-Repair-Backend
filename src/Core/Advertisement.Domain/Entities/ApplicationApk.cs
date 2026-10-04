namespace Advertisement.Domain.Entities;

public class ApplicationApk
{
    public int Id { get; set; }
    public string AppName { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string VersionName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? ReleaseNotes { get; set; }
    public DateTime ReleasedDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
