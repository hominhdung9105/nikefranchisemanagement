using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class PackageSelectionConfiguration : IEntityTypeConfiguration<PackageSelection>
    {
        public void Configure(EntityTypeBuilder<PackageSelection> builder)
        {
            builder.ToTable("PackageSelections");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProposedRoyaltyRate).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.ProposedDurationMonths).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(2000);
            builder.Property(x => x.SelectedBy).IsRequired();

            // Each application can have at most one package selection
            builder.HasIndex(x => x.ApplicationId).IsUnique();

            builder.HasOne(x => x.Application)
                .WithOne(x => x.PackageSelection)
                .HasForeignKey<PackageSelection>(x => x.ApplicationId);

            builder.HasOne(x => x.Package)
                .WithMany(x => x.PackageSelections)
                .HasForeignKey(x => x.PackageId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
