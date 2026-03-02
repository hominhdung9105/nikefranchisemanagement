using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Enums;

namespace Product.Infrastructure.Configuration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product.Domain.Entities.Product>
    {
        public void Configure(EntityTypeBuilder<Product.Domain.Entities.Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .HasColumnType("nvarchar(max)");

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(p => p.Code)
                .IsUnique();

            builder.Property(p => p.Technology)
                .HasMaxLength(100);

            builder.Property(p => p.Gender)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(p => p.BasePrice)
                .HasPrecision(18, 2);

            builder.Property(p => p.Status)
                .HasConversion<byte>()
                .IsRequired()
                .HasDefaultValue(ProductStatus.Active);

            // Cross-service references — no physical FK
            builder.Property(p => p.WarrantyPolicyId);
            builder.Property(p => p.ReturnPolicyId);

            // Relationships
            builder.HasMany(p => p.Variants)
                .WithOne(v => v.Product)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Images)
                .WithOne(i => i.Product)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.CategoryMappings)
                .WithOne(m => m.Product)
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
