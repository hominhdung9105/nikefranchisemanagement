using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Loyalty.Domain.Entities;

namespace Loyalty.Infrastructure.Configuration
{
    public class LoyaltyAccountConfiguration : IEntityTypeConfiguration<LoyaltyAccount>
    {
        public void Configure(EntityTypeBuilder<LoyaltyAccount> builder)
        {
            builder.ToTable("LoyaltyAccounts");

            builder.HasKey(a => a.Id);

            // Cross-service reference to UserProfile.CustomerProfiles - no physical FK
            builder.Property(a => a.CustomerId)
                .IsRequired();

            builder.HasIndex(a => a.CustomerId)
                .IsUnique()
                .HasDatabaseName("IX_LoyaltyAccounts_CustomerId");

            builder.Property(a => a.TierId)
                .IsRequired();

            builder.Property(a => a.CurrentPoints)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(a => a.TotalEarnedPoints)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(a => a.TotalSpent)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            builder.Property(a => a.UpdatedAt);

            // Relationships
            builder.HasMany(a => a.PointTransactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(a => a.TierId);
            builder.HasIndex(a => a.TotalSpent);
        }
    }
}
