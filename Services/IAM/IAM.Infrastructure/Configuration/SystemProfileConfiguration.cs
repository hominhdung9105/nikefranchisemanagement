using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IAM.Infrastructure.Configuration
{
    public class SystemProfileConfiguration : IEntityTypeConfiguration<SystemProfile>
    {
        public void Configure(EntityTypeBuilder<SystemProfile> builder)
        {
            builder.ToTable("SystemProfiles");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.PreferredRegion)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
