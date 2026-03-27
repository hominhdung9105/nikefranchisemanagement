using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class FranchiseeConfiguration : IEntityTypeConfiguration<Franchisee>
    {
        public void Configure(EntityTypeBuilder<Franchisee> builder)
        {
            builder.ToTable("Franchisees");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId).IsRequired(false);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
            builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(x => x.NationalId).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();

            builder.HasIndex(x => x.UserId)
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL");
            builder.HasIndex(x => x.Email);

            builder.HasMany(x => x.Contracts)
                .WithOne(x => x.Franchisee)
                .HasForeignKey(x => x.FranchiseeId);

            builder.HasMany(x => x.RoyaltyTransactions)
                .WithOne(x => x.Franchisee)
                .HasForeignKey(x => x.FranchiseeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
