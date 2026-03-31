using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Configuration
{
    public class InspectorProfileConfiguration : IEntityTypeConfiguration<InspectorProfile>
    {
        public void Configure(EntityTypeBuilder<InspectorProfile> builder)
        {
            builder.ToTable("InspectorProfiles");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.Region)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.MaxActiveStores)
                .IsRequired()
                .HasDefaultValue(5);

            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.UpdatedAt);

            builder.HasIndex(x => new { x.Region, x.IsActive });
        }
    }
}
