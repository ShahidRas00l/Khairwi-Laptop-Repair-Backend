using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.OrderConfig;

public class OrderPaymentMethodLogConfiguration : IEntityTypeConfiguration<OrderPaymentMethodLog>
{
    public void Configure(EntityTypeBuilder<OrderPaymentMethodLog> builder)
    {
        builder.ToTable("OrderPaymentMethodLogs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.PreviousPaymentMethod)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(l => l.NewPaymentMethod)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(l => l.PreviousCardAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.PreviousCashAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.PreviousTenderedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.NewCardAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.NewCashAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.NewTenderedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(l => l.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(l => l.ChangedAt)
            .IsRequired();

        builder.HasOne(l => l.Order)
            .WithMany(o => o.PaymentMethodLogs)
            .HasForeignKey(l => l.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.ChangedByUser)
            .WithMany()
            .HasForeignKey(l => l.ChangedBy)
            .OnDelete(DeleteBehavior.NoAction);
    }
}