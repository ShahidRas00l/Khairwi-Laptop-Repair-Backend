using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration;

public class CustomerDeviceStatusLogConfiguration : IEntityTypeConfiguration<CustomerDeviceStatusLog>
{
    public void Configure(EntityTypeBuilder<CustomerDeviceStatusLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Notes).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.OldStatus).IsRequired();
        builder.Property(x => x.NewStatus).IsRequired();
        builder.Property(x => x.ChangedBy).IsRequired();
        
        builder.HasOne(x => x.CustomerDevice)
            .WithMany()
            .HasForeignKey(x => x.CustomerDeviceId)
            .OnDelete(DeleteBehavior.Cascade);
 
        builder.HasIndex(x => new { x.CustomerDeviceId, x.CreatedTime }).IsDescending(false, true);
    }
}
