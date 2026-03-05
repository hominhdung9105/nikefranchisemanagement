using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Order.Infrastructure.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order.Domain.Entities.Order>
    {
        public void Configure(EntityTypeBuilder<Order.Domain.Entities.Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(o => o.Code)
                .IsUnique();

            builder.Property(o => o.StoreId).IsRequired();
            builder.Property(o => o.FranchiseeId).IsRequired();
            builder.Property(o => o.CreatedBy).IsRequired();

            builder.Property(o => o.OrderType)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.PaymentMethod)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.PaymentStatus)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.SubTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(o => o.DiscountAmount)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(o => o.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(o => o.RoyaltyRate)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            builder.Property(o => o.RoyaltyFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(o => o.NetRevenue)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(o => o.Note)
                .HasMaxLength(500);

            builder.Property(o => o.CreatedAt)
                .IsRequired();

            // Relationships
            builder.HasMany(o => o.OrderItems)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(o => o.StoreId);
            builder.HasIndex(o => o.FranchiseeId);
            builder.HasIndex(o => o.CreatedAt);
        }
    }
}
