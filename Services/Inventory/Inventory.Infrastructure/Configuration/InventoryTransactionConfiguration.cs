using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Entities;

namespace Inventory.Infrastructure.Configuration
{
    public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            builder.ToTable("InventoryTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.StoreId)
                .IsRequired();

            // Cross-service reference to Product.ProductVariants - no physical FK
            builder.Property(t => t.ProductVariantId)
                .IsRequired();

            builder.Property(t => t.TransactionType)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(t => t.Quantity)
                .IsRequired();

            builder.Property(t => t.ReferenceType)
                .HasMaxLength(50);

            builder.Property(t => t.ReferenceId);

            builder.Property(t => t.Note)
                .HasMaxLength(500);

            // Cross-service reference to IAM.Users - no physical FK
            builder.Property(t => t.CreatedBy)
                .IsRequired();

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(t => t.StoreId);
            builder.HasIndex(t => t.ProductVariantId);
            builder.HasIndex(t => t.TransactionType);
            builder.HasIndex(t => new { t.ReferenceType, t.ReferenceId });
            builder.HasIndex(t => t.CreatedAt);
        }
    }
}
