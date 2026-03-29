using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Franchise.Domain.Entities;

namespace Franchise.Infrastructure.Configuration
{
    public class ConstructionProgressConfiguration : IEntityTypeConfiguration<ConstructionProgress>
    {
        public void Configure(EntityTypeBuilder<ConstructionProgress> builder)
        {
            builder.ToTable("ConstructionProgresses");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.StageName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.Property(x => x.ImageUrl).HasMaxLength(2000);
            builder.Property(x => x.InspectorId).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();

            // Indexes
            builder.HasIndex(x => x.StoreId);
            builder.HasIndex(x => x.InspectorId);

            // No foreign key to Store entity - StoreId is just a reference
            // to Inventory service's Store entity
        }
    }
}
