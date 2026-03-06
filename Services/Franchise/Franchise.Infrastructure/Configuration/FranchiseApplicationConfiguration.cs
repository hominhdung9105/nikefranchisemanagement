using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class FranchiseApplicationConfiguration : IEntityTypeConfiguration<FranchiseApplication>
    {
        public void Configure(EntityTypeBuilder<FranchiseApplication> builder)
        {
            builder.ToTable("FranchiseApplications");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
            builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(x => x.NationalId).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Address).IsRequired().HasMaxLength(500);
            builder.Property(x => x.BusinessExperience).HasMaxLength(2000);
            builder.Property(x => x.ExpectedCapital).HasColumnType("decimal(18,2)");
            builder.Property(x => x.PreferredRegion).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.RejectReason).HasMaxLength(1000);
            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Email);
            builder.HasIndex(x => x.AssignedConsultantId);
            builder.HasIndex(x => x.Status);

            // One-to-one with Franchisee
            builder.HasOne(x => x.Franchisee)
                .WithOne(x => x.Application)
                .HasForeignKey<Franchisee>(x => x.ApplicationId);
        }
    }
}
