using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.OrderConfig;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Number).IsRequired().HasMaxLength(50);

        builder.Property(i => i.SubTotal).HasPrecision(18, 2);

        builder.Property(i => i.GrandTotal).HasPrecision(18, 2);

        builder.Property(i => i.PaymentIntentId).IsRequired(false).HasMaxLength(100);

        builder.Property(i => i.PaymentIntentStatus).IsRequired(false).HasMaxLength(50);

        builder.HasMany(i => i.Items)
               .WithOne(ii => ii.Invoice)
               .HasForeignKey(ii => ii.InvoiceId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.PlacedBy)
               .WithMany(ii => ii.Orders)
               .HasForeignKey(ii => ii.PlacedById)
               .OnDelete(DeleteBehavior.NoAction);
    }
}