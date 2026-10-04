using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.OrderConfig;

public class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
{
    public void Configure(EntityTypeBuilder<ReturnItem> builder)
    {
        builder.HasKey(ri => ri.Id);
        builder.Property(ri => ri.Name).IsRequired().HasMaxLength(500);
        builder.Property(ri => ri.RefundAmount).HasPrecision(18, 2);
        builder.Property(ri => ri.Reason).HasMaxLength(1000);
        builder.HasOne(ri => ri.Return)
            .WithMany(r => r.Items)
            .HasForeignKey(ri => ri.ReturnId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
