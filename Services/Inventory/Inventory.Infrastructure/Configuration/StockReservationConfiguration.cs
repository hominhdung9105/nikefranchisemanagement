using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Configuration
{
    public class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
    {
        public void Configure(EntityTypeBuilder<StockReservation> builder)
        {
            builder.ToTable("StockReservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.OrderId)
                .IsRequired();

            builder.Property(r => r.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.ProductVariantId)
                .IsRequired();

            builder.Property(r => r.SKU)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.StoreId)
                .IsRequired();

            builder.Property(r => r.Quantity)
                .IsRequired();

            builder.Property(r => r.ReservedAt)
                .IsRequired();

            builder.Property(r => r.ExpiresAt)
                .IsRequired();

            builder.Property(r => r.CompletedAt);

            builder.Property(r => r.Status)
                .HasConversion<byte>()
                .IsRequired();

            // Relationships
            builder.HasOne(r => r.Store)
                .WithMany()
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes for performance (CRITICAL for Step 4 & 9)
            builder.HasIndex(r => r.OrderId)
                .HasDatabaseName("IX_StockReservations_OrderId");

            builder.HasIndex(r => new { r.OrderId, r.ProductVariantId })
                .HasDatabaseName("IX_StockReservations_OrderId_VariantId");

            builder.HasIndex(r => r.ExpiresAt)
                .HasDatabaseName("IX_StockReservations_ExpiresAt");

            builder.HasIndex(r => r.Status)
                .HasDatabaseName("IX_StockReservations_Status");

            builder.HasIndex(r => new { r.Status, r.ExpiresAt })
                .HasDatabaseName("IX_StockReservations_Status_ExpiresAt");
        }
    }
}
