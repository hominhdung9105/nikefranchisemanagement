using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IAM.Infrastructure.Configuration
{
    public class FranchiseeProfileConfiguration : IEntityTypeConfiguration<FranchiseeProfile>
    {
        public void Configure(EntityTypeBuilder<FranchiseeProfile> builder)
        {
            builder.ToTable("FranchiseeProfiles");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.FranchiseeId)
                .IsRequired();

            builder.Property(x => x.StoreId)
                .IsRequired(false);

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(x => x.NationalId)
                .HasMaxLength(50);
        }
    }
}
