using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class BookRepairConfiguration : IEntityTypeConfiguration<BookRepair>
{
    public void Configure(EntityTypeBuilder<BookRepair> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Number).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Contact).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Make).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Model).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Imei).HasMaxLength(100);
        builder.Property(x => x.DescriptionOfFault).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.DeviceName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.AgreedAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.DepositAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.RemainingAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Status).IsRequired();

        builder.HasOne(x => x.Store)
            .WithMany()
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
