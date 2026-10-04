using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class ApplicationApkConfiguration : IEntityTypeConfiguration<ApplicationApk>
{
    public void Configure(EntityTypeBuilder<ApplicationApk> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AppName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.VersionCode)
            .IsRequired();

        builder.Property(a => a.VersionName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Url)
            .IsRequired();

        builder.Property(a => a.ReleaseNotes)
            .HasMaxLength(1000);

        builder.Property(a => a.ReleasedDate)
            .IsRequired();

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(a => a.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(a => a.UpdatedAt);

        builder.HasIndex(a => new { a.VersionCode })
            .IsUnique();

        builder.HasIndex(a => a.IsActive);
    }
}
