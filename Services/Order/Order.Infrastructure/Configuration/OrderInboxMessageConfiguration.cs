using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration;

public class OrderInboxMessageConfiguration : IEntityTypeConfiguration<OrderInboxMessage>
{
    public void Configure(EntityTypeBuilder<OrderInboxMessage> builder)
    {
        builder.ToTable("OrderInboxMessages");
        builder.HasKey(x => x.MessageId);

        builder.Property(x => x.Type).IsRequired().HasMaxLength(200);
        builder.Property(x => x.AggregateId).IsRequired();
        builder.Property(x => x.ProcessedAt).IsRequired();
    }
}
