using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.ProductConfig;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.ProductId).IsRequired();
        builder.Property(v => v.ColorId).IsRequired();
        builder.Property(v => v.ModelId).IsRequired();
        builder.HasIndex(v => new { v.ProductId, v.ColorId, v.ModelId }).IsUnique();
        builder.HasOne(v => v.Product).WithMany().HasForeignKey(v => v.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(v => v.Color).WithMany().HasForeignKey(v => v.ColorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(v => v.Model).WithMany().HasForeignKey(v => v.ModelId).OnDelete(DeleteBehavior.Restrict);
    }
}
