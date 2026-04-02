using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class ConsultantProfileConfiguration : IEntityTypeConfiguration<ConsultantProfile>
    {
        public void Configure(EntityTypeBuilder<ConsultantProfile> builder)
        {
            builder.ToTable("ConsultantProfiles");
            
            builder.HasKey(x => x.UserId);

            builder.Property(x => x.Region)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.MaxActiveApplications)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();
        }
    }
}
