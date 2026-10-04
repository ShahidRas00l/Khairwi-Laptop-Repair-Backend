using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.TransactionConfig;

public class TransactionCategoryConfig : IEntityTypeConfiguration<TransactionCategory>
{
    public void Configure(EntityTypeBuilder<TransactionCategory> builder)
    {

        builder.HasKey(tc => tc.Id);

        builder.Property(tc => tc.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(tc => tc.Transactions)
            .WithOne(t => t.TransactionCategory)
            .HasForeignKey(t => t.TransactionCategoryId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}
