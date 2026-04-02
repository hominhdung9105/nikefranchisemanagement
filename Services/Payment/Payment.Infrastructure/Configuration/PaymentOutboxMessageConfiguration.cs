using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Configuration;

public class PaymentOutboxMessageConfiguration : IEntityTypeConfiguration<PaymentOutboxMessage>
{
    public void Configure(EntityTypeBuilder<PaymentOutboxMessage> builder)
    {
        builder.ToTable("PaymentOutboxMessages");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.AggregateType).IsRequired().HasMaxLength(100);
        builder.Property(x => x.AggregateId).IsRequired();
        builder.Property(x => x.Type).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Payload).IsRequired();
        builder.Property(x => x.Error).HasMaxLength(2000);

        builder.HasIndex(x => new { x.AggregateType, x.AggregateId, x.Type }).IsUnique();
        builder.HasIndex(x => x.ProcessedAt);
    }
}
