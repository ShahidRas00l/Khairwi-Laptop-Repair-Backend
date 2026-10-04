using Advertisement.Domain.Entities;
using Advertisement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.TransactionConfig;

public class TransactionConfig : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.Date)
            .IsRequired()
            .HasColumnType("datetime");

        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.Type)
            .IsRequired()
            .HasDefaultValue(TransactionType.Expense);

        builder.HasOne(t => t.Supplier)
            .WithMany(s => s.Transactions)
            .HasForeignKey(t => t.SupplierId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        // Index on Type for filtering transactions by type
        builder.HasIndex(t => t.Type);
    }
}
