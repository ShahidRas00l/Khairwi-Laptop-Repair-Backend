using Advertisement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Advertisement.Infrastructure.Persistence.Configuration.ActivityConfig;

public class ActivityConfig : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(c => c.Title).HasMaxLength(100);

        builder.Property(c => c.Description).HasMaxLength(400);

        builder.Property(c => c.IconColor).HasMaxLength(50);

        builder.Property(c => c.EntityType).HasMaxLength(50);
    }
}
