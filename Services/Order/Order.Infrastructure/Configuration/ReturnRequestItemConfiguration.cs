using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration
{
    public class ReturnRequestItemConfiguration : IEntityTypeConfiguration<ReturnRequestItem>
    {
        public void Configure(EntityTypeBuilder<ReturnRequestItem> builder)
        {
            builder.ToTable("ReturnRequestItems");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.ReturnRequestId)
                .IsRequired();

            builder.Property(i => i.OrderItemId)
                .IsRequired();

            builder.Property(i => i.Quantity)
                .IsRequired();

            builder.Property(i => i.Reason)
                .HasMaxLength(500);

            // Indexes
            builder.HasIndex(i => i.ReturnRequestId);
            builder.HasIndex(i => i.OrderItemId);
        }
    }
}
