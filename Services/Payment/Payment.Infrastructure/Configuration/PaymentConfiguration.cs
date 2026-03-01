using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Configuration
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment.Domain.Entities.Payment>
    {
        public void Configure(EntityTypeBuilder<Payment.Domain.Entities.Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.Id);

            // Cross-service reference to Order.Orders - no physical FK
            builder.Property(p => p.OrderId)
                .IsRequired();

            builder.Property(p => p.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Method)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(p => p.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.TransactionCode)
                .HasMaxLength(200);

            builder.Property(p => p.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(p => p.GatewayResponse)
                .HasColumnType("nvarchar(max)");

            builder.Property(p => p.PaidAt);

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.ExpiresAt);

            // Relationships
            builder.HasMany(p => p.Refunds)
                .WithOne(r => r.Payment)
                .HasForeignKey(r => r.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(p => p.OrderId);
            builder.HasIndex(p => p.TransactionCode);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.Method);
            builder.HasIndex(p => p.CreatedAt);
            builder.HasIndex(p => p.ExpiresAt);
        }
    }
}
