using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.StoreTerminalConfig;

public class StoreTerminalConfiguration : IEntityTypeConfiguration<StoreTerminal>
{
    public void Configure(EntityTypeBuilder<StoreTerminal> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.DojoTerminalId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Tid)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Status)
            .IsRequired(false)
            .HasMaxLength(50);

        builder.HasOne(e => e.Store)
            .WithMany()
            .HasForeignKey(e => e.StoreId);

        builder.HasIndex(e => e.DojoTerminalId)
            .IsUnique();
    }
}
