using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.WalkInPurchaseConfig;

public class WalkInPurchaseTransferLogConfiguration : IEntityTypeConfiguration<WalkInPurchaseTransferLog>
{
    public void Configure(EntityTypeBuilder<WalkInPurchaseTransferLog> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.TransferredBy).IsRequired();
        builder.Property(x => x.FromStoreId).IsRequired();
        builder.Property(x => x.ToStoreId).IsRequired();

        builder.HasOne(x => x.WalkInPurchase)
            .WithMany()
            .HasForeignKey(x => x.WalkInPurchaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.FromStore)
            .WithMany()
            .HasForeignKey(x => x.FromStoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ToStore)
            .WithMany()
            .HasForeignKey(x => x.ToStoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TransferredByUser)
            .WithMany()
            .HasForeignKey(x => x.TransferredBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for efficient queries
        builder.HasIndex(x => new { x.WalkInPurchaseId, x.CreatedTime }).IsDescending(false, true);
        builder.HasIndex(x => new { x.FromStoreId, x.CreatedTime }).IsDescending(false, true);
        builder.HasIndex(x => new { x.ToStoreId, x.CreatedTime }).IsDescending(false, true);
    }
}
