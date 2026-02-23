using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using Product.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Infrastructure.Persistence
{
    public class ProductDbContextSeed
    {
        private readonly ProductDbContext _context;

        // Fixed GUIDs for test categories
        private static readonly Guid MenCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        private static readonly Guid WomenCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000002");
        private static readonly Guid KidsCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000003");
        private static readonly Guid ShoesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000004");
        private static readonly Guid ClothingCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000005");
        private static readonly Guid AccessoriesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000006");

        public ProductDbContextSeed(ProductDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed categories
            var categories = GetPreconfiguredCategories();
            await _context.Categories.AddRangeAsync(categories);
            await _context.SaveChangesAsync();

            // Seed products with variants and images
            var products = GetPreconfiguredProducts();
            await _context.Products.AddRangeAsync(products);
            await _context.SaveChangesAsync();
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
            var products = new List<Product.Domain.Entities.Product>
            {
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                    Name = "Nike Air Force 1 '07",
                    Description = "The radiance lives on in the Nike Air Force 1 '07, the b-ball icon that puts a fresh spin on what you know best: crisp leather, bold colors and the perfect amount of flash to make you shine.",
                    Code = "CW2288-111",
                    Technology = "Air",
                    Gender = ProductGender.Men,
                    BasePrice = 110.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000001"), Color = "White", Size = "8", Sku = "CW2288-111-8", CurrentPrice = 110.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000002"), Color = "White", Size = "9", Sku = "CW2288-111-9", CurrentPrice = 110.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000003"), Color = "White", Size = "10", Sku = "CW2288-111-10", CurrentPrice = 110.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000004"), Color = "Black", Size = "8", Sku = "CW2288-001-8", CurrentPrice = 110.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/b7d9211c-26e7-431a-ac24-b0540fb3c00f/air-force-1-07-mens-shoes-jBrhbr.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow },
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/3cc96f43-47b6-43cb-951d-d8f73bb2f912/air-force-1-07-mens-shoes-jBrhbr.png", IsMain = false, SortOrder = 1, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                    Name = "Nike Air Max 90",
                    Description = "Nothing as fly, nothing as comfortable, nothing as proven. The Nike Air Max 90 stays true to its OG running roots with the iconic Waffle sole, stitched overlays and classic TPU accents.",
                    Code = "CN8490-100",
                    Technology = "Air Max",
                    Gender = ProductGender.Men,
                    BasePrice = 130.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000005"), Color = "White/Wolf Grey/Black", Size = "8", Sku = "CN8490-100-8", CurrentPrice = 130.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000006"), Color = "White/Wolf Grey/Black", Size = "9", Sku = "CN8490-100-9", CurrentPrice = 130.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/wzitsrb4oucx9xm9ouwc/air-max-90-mens-shoes-6n3vKB.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                    Name = "Nike Pegasus 40",
                    Description = "A springy ride for every run, the Peg's familiar, just-for-you feel returns to help you accomplish your goals.",
                    Code = "DV3853-101",
                    Technology = "Zoom Air",
                    Gender = ProductGender.Men,
                    BasePrice = 130.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000007"), Color = "White/Coconut Milk/Volt/Black", Size = "9", Sku = "DV3853-101-9", CurrentPrice = 130.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/8c60g1y6/pegasus-40-road-running-shoes-50g1y6.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                }
            };

            return products;
        }
    }
}
