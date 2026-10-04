using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.OrderConfig;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(ii => ii.Id);

        builder.Property(ii => ii.Name).IsRequired().HasMaxLength(500);
        
        builder.Property(ii => ii.Description).IsRequired(false).HasMaxLength(2000);
        
        builder.Property(ii => ii.SellPrice).HasPrecision(18, 2);
        
        builder.Property(ii => ii.TotalPrice).HasPrecision(18, 2);
        
        builder.Property(ii => ii.Discount).HasPrecision(18, 2).HasDefaultValue(0);
        
        builder.Property(ii => ii.TotalDiscount).HasPrecision(18, 2).HasDefaultValue(0);
        
        builder.Property(ii => ii.Quantity).IsRequired();

        builder.Property(p => p.Color)
        .IsRequired(false)
        .HasMaxLength(100);

        builder.Property(p => p.ModelNumber)
        .IsRequired(false)
        .HasMaxLength(400);
    }
}