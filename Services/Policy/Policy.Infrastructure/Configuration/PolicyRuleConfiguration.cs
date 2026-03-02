using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Policy.Domain.Entities;

namespace Policy.Infrastructure.Configuration
{
    public class PolicyRuleConfiguration : IEntityTypeConfiguration<PolicyRule>
    {
        public void Configure(EntityTypeBuilder<PolicyRule> builder)
        {
            builder.ToTable("PolicyRules");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.PolicyId)
                .IsRequired();

            builder.Property(r => r.RuleKey)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.RuleValue)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // Unique constraint: UNIQUE(PolicyId, RuleKey)
            builder.HasIndex(r => new { r.PolicyId, r.RuleKey })
                .IsUnique()
                .HasDatabaseName("IX_PolicyRules_PolicyId_RuleKey");

            // Foreign Key relationship is configured in PolicyConfiguration
        }
    }
}
