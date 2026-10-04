using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class DeviceLogConfiguration : IEntityTypeConfiguration<DeviceLog>
{
    public void Configure(EntityTypeBuilder<DeviceLog> builder)
    {
        builder.ToTable("DeviceLogs");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Action)
            .IsRequired();

        builder.Property(d => d.Notes)
            .HasMaxLength(1000);

        builder.Property(d => d.LoggedByName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.LoggedAt)
            .IsRequired();

        builder.Property(d => d.PurchaseDate); // Nullable purchase date

        builder.HasOne(d => d.Device)
            .WithMany()
            .HasForeignKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.LoggedByUser)
            .WithMany()
            .HasForeignKey(d => d.LoggedBy)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(d => new { d.DeviceId, d.LoggedAt });
        builder.HasIndex(d => d.StoreId);
        builder.HasIndex(d => d.PurchaseDate);
    }
}