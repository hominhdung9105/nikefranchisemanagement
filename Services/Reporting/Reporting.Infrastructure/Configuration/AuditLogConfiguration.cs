using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Entities;

namespace Reporting.Infrastructure.Configuration
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.ServiceName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.EntityType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.EntityId);

            // Cross-service reference to IAM.Users - no physical FK
            builder.Property(a => a.UserId);

            builder.Property(a => a.OldData)
                .HasColumnType("nvarchar(max)");

            builder.Property(a => a.NewData)
                .HasColumnType("nvarchar(max)");

            builder.Property(a => a.IpAddress)
                .HasMaxLength(45); // IPv6 length

            builder.Property(a => a.UserAgent)
                .HasMaxLength(500);

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            // Indexes for common queries
            builder.HasIndex(a => a.ServiceName);
            builder.HasIndex(a => a.Action);
            builder.HasIndex(a => a.EntityType);
            builder.HasIndex(a => new { a.EntityType, a.EntityId });
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => a.CreatedAt);
        }
    }
}
