using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Configuration
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment.Domain.Entities.Payment>
    {
        public void Configure(EntityTypeBuilder<Payment.Domain.Entities.Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrderId).IsRequired();
            builder.Property(x => x.OrderCode).IsRequired().HasMaxLength(50);
            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.CreatedBy).IsRequired();

            builder.Property(x => x.Method)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.TransactionCode)
                .HasMaxLength(255);

            builder.Property(x => x.PaidAt).IsRequired();

            builder.HasIndex(x => x.OrderId);
            builder.HasIndex(x => x.StoreId);
        }
    }
}
