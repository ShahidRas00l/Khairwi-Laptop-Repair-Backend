using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Symbol)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasMany(e => e.Stores)
            .WithOne(s => s.Currency)
            .HasForeignKey(s => s.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Currency { Id = 1, Code = "GBP", Name = "British Pound", Symbol = "£", IsActive = true },
            new Currency { Id = 2, Code = "PKR", Name = "Pakistani Rupee", Symbol = "Rs", IsActive = true },
            new Currency { Id = 3, Code = "USD", Name = "US Dollar", Symbol = "$", IsActive = true },
            new Currency { Id = 4, Code = "EUR", Name = "Euro", Symbol = "€", IsActive = true },
            new Currency { Id = 5, Code = "AED", Name = "UAE Dirham", Symbol = "AED", IsActive = true },
            new Currency { Id = 6, Code = "SAR", Name = "Saudi Riyal", Symbol = "SAR", IsActive = true },
            new Currency { Id = 7, Code = "INR", Name = "Indian Rupee", Symbol = "₹", IsActive = true },
            new Currency { Id = 8, Code = "CAD", Name = "Canadian Dollar", Symbol = "CA$", IsActive = true },
            new Currency { Id = 9, Code = "AUD", Name = "Australian Dollar", Symbol = "A$", IsActive = true },
            new Currency { Id = 10, Code = "TRY", Name = "Turkish Lira", Symbol = "₺", IsActive = true },
            new Currency { Id = 11, Code = "BDT", Name = "Bangladeshi Taka", Symbol = "৳", IsActive = true },
            new Currency { Id = 12, Code = "NPR", Name = "Nepalese Rupee", Symbol = "Rs", IsActive = true });
    }
}
