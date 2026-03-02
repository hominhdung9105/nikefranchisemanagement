using System;
using System.Collections.Generic;
using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Code { get; set; } = string.Empty; // Material Number / Style Code
        public string? Technology { get; set; } // e.g., Air Max, React
        public ProductGender Gender { get; set; }
        public decimal BasePrice { get; set; }
        public ProductStatus Status { get; set; } = ProductStatus.Active;

        // Cross-service references to Policy Service (no physical FK)
        public Guid? WarrantyPolicyId { get; set; }
        public Guid? ReturnPolicyId { get; set; }

        public ICollection<ProductCategoryMapping> CategoryMappings { get; set; } = new List<ProductCategoryMapping>();
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
