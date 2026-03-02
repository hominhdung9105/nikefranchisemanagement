using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Loyalty.Domain.Entities;

namespace Loyalty.Infrastructure.Configuration
{
    public class LoyaltyTierConfiguration : IEntityTypeConfiguration<LoyaltyTier>
    {
        public void Configure(EntityTypeBuilder<LoyaltyTier> builder)
        {
            builder.ToTable("LoyaltyTiers");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.MinSpending)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(t => t.PointMultiplier)
                .HasPrecision(5, 2)
                .IsRequired()
                .HasDefaultValue(1.0m);

            builder.Property(t => t.Benefits)
                .HasColumnType("nvarchar(max)");

            builder.Property(t => t.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(t => t.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            // Relationships
            builder.HasMany(t => t.LoyaltyAccounts)
                .WithOne(a => a.Tier)
                .HasForeignKey(a => a.TierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(t => t.Name);
            builder.HasIndex(t => t.MinSpending);
            builder.HasIndex(t => t.IsActive);
            builder.HasIndex(t => t.SortOrder);
        }
    }
}
