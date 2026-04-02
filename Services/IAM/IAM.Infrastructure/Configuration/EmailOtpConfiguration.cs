using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IAM.Infrastructure.Configuration
{
    public class EmailOtpConfiguration : IEntityTypeConfiguration<EmailOtp>
    {
        public void Configure(EntityTypeBuilder<EmailOtp> builder)
        {
            builder.ToTable("EmailOtps");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.CodeHash)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(x => x.Purpose)
                .IsRequired()
                .HasConversion<int>();

            builder.HasIndex(x => new { x.Email, x.Purpose, x.CreatedAt });

            builder.HasOne(x => x.User)
                .WithMany(x => x.EmailOtps)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
