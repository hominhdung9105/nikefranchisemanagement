using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Configuration
{
    public class RefundConfiguration : IEntityTypeConfiguration<Refund>
    {
        public void Configure(EntityTypeBuilder<Refund> builder)
        {
            builder.ToTable("Refunds");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.PaymentId)
                .IsRequired();

            // Cross-service reference to Order.ReturnRequests - no physical FK
            builder.Property(r => r.ReturnRequestId)
                .IsRequired();

            builder.Property(r => r.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(r => r.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(r => r.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(r => r.ProcessedAt);

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(r => r.PaymentId);
            builder.HasIndex(r => r.ReturnRequestId);
            builder.HasIndex(r => r.Status);
            builder.HasIndex(r => r.CreatedAt);
        }
    }
}
