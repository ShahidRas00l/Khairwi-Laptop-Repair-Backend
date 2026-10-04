using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.OrderConfig;

public class ReturnConfiguration : IEntityTypeConfiguration<Return>
{
    public void Configure(EntityTypeBuilder<Return> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Notes).HasMaxLength(2000);
        
        builder.Property(r => r.TotalRefundAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.Property(r => r.CashRefundAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(r => r.CardRefundAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(r => r.ReturnedBy)
            .WithMany()
            .HasForeignKey(r => r.ReturnedById)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(r => r.Items)
            .WithOne(ri => ri.Return)
            .HasForeignKey(ri => ri.ReturnId);
    }
}
