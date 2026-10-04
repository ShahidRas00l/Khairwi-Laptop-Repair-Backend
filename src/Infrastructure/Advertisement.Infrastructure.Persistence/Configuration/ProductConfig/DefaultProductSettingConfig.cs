using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.ProductConfig;

public class DefaultProductSettingConfig : IEntityTypeConfiguration<DefaultProductSetting>
{
    public void Configure(EntityTypeBuilder<DefaultProductSetting> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SalePrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired(false);

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.StoreId, x.ProductId })
            .IsUnique();
    }
}
