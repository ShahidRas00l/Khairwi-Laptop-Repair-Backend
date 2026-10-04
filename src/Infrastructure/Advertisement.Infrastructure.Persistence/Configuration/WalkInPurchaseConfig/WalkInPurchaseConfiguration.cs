using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.WalkInPurchaseConfig;

public class WalkInPurchaseConfiguration : IEntityTypeConfiguration<WalkInPurchase>
{
    public void Configure(EntityTypeBuilder<WalkInPurchase> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.SellerName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.DateOfBirth).IsRequired();
        builder.Property(p => p.Address).IsRequired().HasMaxLength(250);
        builder.Property(p => p.Postcode).IsRequired().HasMaxLength(20);
        builder.Property(p => p.ContactNumber1).IsRequired().HasMaxLength(20);
        builder.Property(p => p.ContactNumber2).HasMaxLength(20);

        builder.Property(p => p.ItemMake).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ItemModel).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ItemColour).IsRequired().HasMaxLength(30);
        builder.Property(p => p.ItemNetwork).IsRequired().HasMaxLength(30);
        builder.Property(p => p.ImeiOrSerial).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Password).HasMaxLength(100);
        builder.Property(p => p.ItemDescription).HasMaxLength(500);

        builder.Property(p => p.TransactionDate).IsRequired();
        builder.Property(p => p.AmountPaid).HasColumnType("decimal(18,2)");
        builder.Property(p => p.TotalPaidOutAmount).HasColumnType("decimal(18,2)");

        builder.Property(p => p.SellerSignature).IsRequired(); // base64 string
        builder.Property(p => p.BuyerSignature).IsRequired();  // base64 string

        builder.Property(p => p.ServedBy).IsRequired().HasMaxLength(100);
        builder.Property(p => p.SellerIdImage).HasMaxLength(2000);
        builder.Property(p => p.Time).IsRequired().HasMaxLength(10);

        // Transfer configuration
        builder.Property(p => p.TransferredFromStoreId).IsRequired(false);
        builder.HasOne(p => p.TransferredFromStore)
            .WithMany()
            .HasForeignKey(p => p.TransferredFromStoreId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
