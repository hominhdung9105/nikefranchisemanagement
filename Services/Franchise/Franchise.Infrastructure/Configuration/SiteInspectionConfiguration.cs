using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class SiteInspectionConfiguration : IEntityTypeConfiguration<SiteInspection>
    {
        public void Configure(EntityTypeBuilder<SiteInspection> builder)
        {
            builder.ToTable("SiteInspections");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AddressLine).IsRequired().HasMaxLength(500);
            builder.Property(x => x.City).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Region).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Area).IsRequired().HasColumnType("decimal(10,2)");
            builder.Property(x => x.FrontWidth).HasColumnType("decimal(10,2)");
            builder.Property(x => x.MonthlyRent).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Notes).HasMaxLength(2000);
            builder.Property(x => x.Images).IsRequired().HasMaxLength(4000).HasDefaultValue("[]");
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.AdminReviewNote).HasMaxLength(1000);
            builder.Property(x => x.InspectedBy).IsRequired();

            // Each application can have at most one site inspection
            builder.HasIndex(x => x.ApplicationId).IsUnique();
            builder.HasIndex(x => x.Status);

            builder.HasOne(x => x.Application)
                .WithOne(x => x.SiteInspection)
                .HasForeignKey<SiteInspection>(x => x.ApplicationId);
        }
    }
}
