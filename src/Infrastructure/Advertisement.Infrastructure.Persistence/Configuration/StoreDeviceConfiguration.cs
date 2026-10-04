using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class StoreDeviceConfiguration : IEntityTypeConfiguration<StoreDevice>
{
    public void Configure(EntityTypeBuilder<StoreDevice> builder)
    {
        builder.HasKey(x => x.Id);
        builder.ToTable("StoreDevices");

        builder.Property(x => x.DeviceIdentifier).IsRequired().HasMaxLength(100);
        builder.Property(x => x.DeviceName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.FriendlyName).HasMaxLength(200);
        builder.Property(x => x.TerminalId).HasMaxLength(100);
        builder.Property(x => x.IsAssigned).IsRequired();

        builder.HasIndex(x => x.DeviceIdentifier).IsUnique();
        builder.HasIndex(x => x.StoreId);

        builder.HasOne(x => x.Store)
            .WithMany()
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}