using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Product.Domain.Entities;

namespace Product.Infrastructure.Configuration
{
    public class ProductCategoryMappingConfiguration : IEntityTypeConfiguration<ProductCategoryMapping>
    {
        public void Configure(EntityTypeBuilder<ProductCategoryMapping> builder)
        {
            builder.ToTable("ProductCategoryMappings");

            builder.HasKey(m => new { m.ProductId, m.CategoryId });
        }
    }
}
