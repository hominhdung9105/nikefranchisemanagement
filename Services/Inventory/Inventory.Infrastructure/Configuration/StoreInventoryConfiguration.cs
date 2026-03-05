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

            builder.Property(i => i.ProductVariantId)
                .IsRequired();

            builder.Property(i => i.Quantity)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(i => i.LowStockThreshold)
                .IsRequired()
                .HasDefaultValue(5);

            builder.Property(i => i.UpdatedAt)
                .IsRequired();

            builder.Property(i => i.RowVersion)
                .IsRowVersion();

            builder.HasIndex(i => new { i.StoreId, i.ProductVariantId })
                .IsUnique()
                .HasDatabaseName("IX_Inventories_StoreId_ProductVariantId");

            builder.HasIndex(i => i.ProductVariantId);
        }
    }
}
