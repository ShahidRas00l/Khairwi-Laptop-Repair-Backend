using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.WalkInPurchaseConfig;

internal class PaidOutConfig : IEntityTypeConfiguration<PaidOut>
{
    public void Configure(EntityTypeBuilder<PaidOut> builder)
    {
        builder.HasKey(builder => builder.Id);

        builder.Property(p => p.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.PurchaseId)
            .IsRequired(false);

        builder.HasOne(p => p.Purchase)
            .WithMany()
            .HasForeignKey(p => p.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
