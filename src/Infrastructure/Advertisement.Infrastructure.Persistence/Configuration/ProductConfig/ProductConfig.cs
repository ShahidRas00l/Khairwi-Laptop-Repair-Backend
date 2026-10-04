using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.ProductConfig;

public class ProductConfig : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.Description)
            .IsRequired(false)
            .HasMaxLength(2000);

        builder.Property(p => p.PurchasedPrice)
            .IsRequired();

        builder.Property(p => p.SellingPrice)
            .IsRequired();

        builder.Property(p => p.PurchasedPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Profit)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Status)
            .IsRequired();

        builder.Property(p => p.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.SortNumber)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.Color)
           .IsRequired(false)
           .HasMaxLength(100);

        builder.Property(p => p.Imei1)
           .IsRequired(false)
           .HasMaxLength(100);

        builder.Property(p => p.Imei2)
          .IsRequired(false)
          .HasMaxLength(100);

        builder.Property(p => p.Ram)
          .IsRequired(false)
          .HasMaxLength(100);

        builder.Property(p => p.StorageCapacity)
           .IsRequired(false)
           .HasMaxLength(100);

        builder.Property(p => p.Warranty)
          .IsRequired(false)
          .HasMaxLength(100);

        builder.Property(p => p.Image)
          .IsRequired(false)
          .HasMaxLength(500);

        builder.Property(p => p.SupplierId)
            .IsRequired(false);

        builder.HasOne(p => p.Supplier)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Brand)
            .WithMany(u => u.Products)
            .HasForeignKey(p => p.BrandId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Category)
           .WithMany(u => u.Products)
           .HasForeignKey(p => p.CategoryId)
           .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CaseSeries)
          .WithMany(c=>c.Products)
          .HasForeignKey(x => x.CaseSeriesId)
          .OnDelete(DeleteBehavior.SetNull);
      
        builder.HasOne(x => x.CaseType)
            .WithMany(c => c.Products)
            .HasForeignKey(x => x.CaseTypeId)
            .OnDelete(DeleteBehavior.SetNull);

    }
}
