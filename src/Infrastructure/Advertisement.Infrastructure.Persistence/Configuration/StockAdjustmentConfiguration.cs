using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class StockAdjustmentConfiguration : IEntityTypeConfiguration<StockAdjustment>
{
    public void Configure(EntityTypeBuilder<StockAdjustment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Quantity).IsRequired();
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.AdjustmentDateTime).IsRequired();
        
        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ProductStock)
            .WithMany()
            .HasForeignKey(x => x.ProductStockId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.AdjustedBy)
            .WithMany()
            .HasForeignKey(x => x.AdjustedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TargetPurchaseDate);
        builder.HasIndex(x => new { x.ProductId, x.AdjustmentDateTime });
    }
}
