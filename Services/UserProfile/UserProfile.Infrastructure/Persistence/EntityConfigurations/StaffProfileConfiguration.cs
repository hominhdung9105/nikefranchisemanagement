using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserProfile.Domain.Entities;

namespace UserProfile.Infrastructure.Persistence.EntityConfigurations
{
    public class StaffProfileConfiguration : IEntityTypeConfiguration<StaffProfile>
    {
        public void Configure(EntityTypeBuilder<StaffProfile> builder)
        {
            builder.ToTable("StaffProfiles");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.Position)
                .IsRequired()
                .HasConversion<int>();

            builder.HasOne(x => x.UserProfile)
                .WithOne(x => x.StaffProfile)
                .HasForeignKey<StaffProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
