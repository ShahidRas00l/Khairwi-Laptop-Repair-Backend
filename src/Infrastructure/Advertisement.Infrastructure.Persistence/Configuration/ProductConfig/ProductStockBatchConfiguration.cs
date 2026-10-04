using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.ProductConfig;

public class ProductStockConfiguration : IEntityTypeConfiguration<ProductStock>
{
    public void Configure(EntityTypeBuilder<ProductStock> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.PurchasedPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.PurchasedDate)
            .IsRequired();

        builder.Property(b => b.Quantity)
            .IsRequired();

        builder.Property(b => b.RemainingQuantity)
            .IsRequired();

        builder.Property(b => b.InvoiceNumber)
            .HasMaxLength(100);

        builder.HasOne(b => b.Product)
            .WithMany(p => p.ProductStocks)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b=>b.Variant).WithMany().HasForeignKey(b => b.VariantId).IsRequired(false);

        builder.HasIndex(b => b.InvoiceNumber);
        builder.HasIndex(b => new { b.ProductId, b.PurchasedDate }); 
    }
}
