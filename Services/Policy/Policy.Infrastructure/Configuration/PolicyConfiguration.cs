using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Policy.Domain.Enums;

namespace Policy.Infrastructure.Configuration
{
    public class PolicyConfiguration : IEntityTypeConfiguration<Policy.Domain.Entities.Policy>
    {
        public void Configure(EntityTypeBuilder<Policy.Domain.Entities.Policy> builder)
        {
            builder.ToTable("Policies");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Type)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Content)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(p => p.Version)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(p => p.EffectiveDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.ExpiryDate)
                .HasColumnType("date");

            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.UpdatedAt);

            // Relationships
            builder.HasMany(p => p.Rules)
                .WithOne(r => r.Policy)
                .HasForeignKey(r => r.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(p => p.Type);
            builder.HasIndex(p => p.IsActive);
            builder.HasIndex(p => new { p.EffectiveDate, p.ExpiryDate });
        }
    }
}
