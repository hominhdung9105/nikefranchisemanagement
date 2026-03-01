using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Entities;

namespace Inventory.Infrastructure.Configuration
{
    public class StoreInventoryConfiguration : IEntityTypeConfiguration<StoreInventory>
    {
        public void Configure(EntityTypeBuilder<StoreInventory> builder)
        {
            builder.ToTable("Inventories");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.StoreId)
                .IsRequired();

            // Cross-service reference to Product.ProductVariants - no physical FK
            builder.Property(i => i.ProductVariantId)
                .IsRequired();

            builder.Property(i => i.Quantity)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(i => i.ReservedQuantity)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(i => i.LowStockThreshold)
                .IsRequired()
                .HasDefaultValue(5);

            builder.Property(i => i.UpdatedAt)
                .IsRequired();

            // CRITICAL: RowVersion for optimistic concurrency (Core Flow 1 - Step 4)
            builder.Property(i => i.RowVersion)
                .IsRowVersion(); // SQL Server: ROWVERSION / TIMESTAMP

            // Unique constraint: UNIQUE(StoreId, ProductVariantId)
            builder.HasIndex(i => new { i.StoreId, i.ProductVariantId })
                .IsUnique()
                .HasDatabaseName("IX_Inventories_StoreId_ProductVariantId");

            // Additional indexes
            builder.HasIndex(i => i.ProductVariantId);

            // Ignore computed property
            builder.Ignore(i => i.AvailableQuantity);
        }
    }
}
