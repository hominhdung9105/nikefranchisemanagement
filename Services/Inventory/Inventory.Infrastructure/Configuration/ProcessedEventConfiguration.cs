using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Configuration
{
    public class ProcessedEventConfiguration : IEntityTypeConfiguration<ProcessedEvent>
    {
        public void Configure(EntityTypeBuilder<ProcessedEvent> builder)
        {
            builder.ToTable("ProcessedEvents");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.EventId)
                .IsRequired();

            builder.Property(e => e.EventType)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.ProcessedAt)
                .IsRequired();

            builder.Property(e => e.Metadata)
                .HasMaxLength(1000);

            // CRITICAL: Unique index on EventId for idempotency
            builder.HasIndex(e => e.EventId)
                .IsUnique()
                .HasDatabaseName("IX_ProcessedEvents_EventId_Unique");

            // Index for cleanup queries
            builder.HasIndex(e => e.ProcessedAt)
                .HasDatabaseName("IX_ProcessedEvents_ProcessedAt");

            builder.HasIndex(e => e.EventType)
                .HasDatabaseName("IX_ProcessedEvents_EventType");
        }
    }
}
