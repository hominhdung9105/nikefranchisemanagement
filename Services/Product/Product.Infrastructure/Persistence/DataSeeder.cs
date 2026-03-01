using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using Product.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder with ~100 realistic Nike products for testing
    /// </summary>
    public class DataSeeder
    {
        private readonly ProductDbContext _context;

        // Fixed GUIDs for test categories
        private static readonly Guid MenCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        private static readonly Guid WomenCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000002");
        private static readonly Guid KidsCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000003");
        private static readonly Guid ShoesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000004");
        private static readonly Guid ClothingCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000005");
        private static readonly Guid AccessoriesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000006");

        public DataSeeder(ProductDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed categories only if they don't already exist
            if (!await _context.Categories.AnyAsync())
            {
                var categories = GetPreconfiguredCategories();
                await _context.Categories.AddRangeAsync(categories);
                await _context.SaveChangesAsync();
            }

            // Seed products only if they don't already exist
            if (!await _context.Products.AnyAsync())
            {
                var products = GetPreconfiguredProducts();
                await _context.Products.AddRangeAsync(products);
                await _context.SaveChangesAsync();
            }
        }

        private static IEnumerable<Category> GetPreconfiguredCategories()
        {
            var men = new Category { Id = MenCategoryId, Name = "Men", CreatedDate = DateTime.UtcNow };
            var women = new Category { Id = WomenCategoryId, Name = "Women", CreatedDate = DateTime.UtcNow };
            var kids = new Category { Id = KidsCategoryId, Name = "Kids", CreatedDate = DateTime.UtcNow };

            var shoes = new Category { Id = ShoesCategoryId, Name = "Shoes", ParentCategoryId = MenCategoryId, CreatedDate = DateTime.UtcNow };
            var clothing = new Category { Id = ClothingCategoryId, Name = "Clothing", ParentCategoryId = MenCategoryId, CreatedDate = DateTime.UtcNow };
            var accessories = new Category { Id = AccessoriesCategoryId, Name = "Accessories", ParentCategoryId = WomenCategoryId, CreatedDate = DateTime.UtcNow };

            return new List<Category> { men, women, kids, shoes, clothing, accessories };
        }

        private static IEnumerable<Product.Domain.Entities.Product> GetPreconfiguredProducts()
        {
            // Use ProductDataGenerator to generate ~100 realistic products
            return ProductDataGenerator.GenerateProducts();
        }
    }
}
