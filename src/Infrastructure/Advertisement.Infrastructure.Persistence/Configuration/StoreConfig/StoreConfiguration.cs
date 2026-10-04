using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.StoreConfig;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.HasKey(e => e.Id);


        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.ContactPersonName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.ContactPersonEmail)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.ContactPersonMobile)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(e => e.Status)
            .IsRequired();

        builder.Property(e => e.ShowDefaultData)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.PrinterIp)
            .IsRequired(false)
            .HasMaxLength(30);

        builder.Property(e => e.ApiKey)
            .IsRequired(false)
            .HasMaxLength(500);

        builder.Property(e => e.SoftwareHouseId)
            .IsRequired(false)
            .HasMaxLength(200);

        builder.Property(e => e.ResellerId)
            .IsRequired(false)
            .HasMaxLength(200);
    }
}
