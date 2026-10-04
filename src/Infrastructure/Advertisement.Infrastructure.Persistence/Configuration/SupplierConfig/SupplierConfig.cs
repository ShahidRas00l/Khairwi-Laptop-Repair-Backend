using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.SupplierConfig;

public class SupplierConfig : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.Notes)
            .IsRequired(false)
            .HasMaxLength(1000);


        builder.Property(c => c.ContactPersonName)
            .HasMaxLength(255);

        builder.Property(c => c.ContactPersonEmail)
            .HasMaxLength(255);

        builder.Property(c => c.ContactPersonMobile)
            .HasMaxLength(50);

        builder.Property(c => c.Status)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(c => c.SortNumber)
            .IsRequired()
            .HasDefaultValue(0);
    }
}
