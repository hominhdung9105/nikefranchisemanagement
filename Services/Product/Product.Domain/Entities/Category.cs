using System;
using System.Collections.Generic;

namespace Product.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public ICollection<ProductCategoryMapping> ProductMappings { get; set; } = new List<ProductCategoryMapping>();
    }
}
