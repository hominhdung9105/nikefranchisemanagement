using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Infrastructure.Persistence
{
    public static class ProductDbContextSeed
    {
        public static async Task SeedAsync(ProductDbContext context)
        {
            if (context.Products.Any())
            {
                return; // DB has been seeded
            }

            var categories = GetPreconfiguredCategories();
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var products = GetPreconfiguredProducts(categories);
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        private static IEnumerable<Category> GetPreconfiguredCategories()
        {
            var men = new Category { Name = "Men" };
            var women = new Category { Name = "Women" };
            var kids = new Category { Name = "Kids" };

            var shoes = new Category { Name = "Shoes", ParentCategory = men }; // Example: Shoes under Men
            var clothing = new Category { Name = "Clothing", ParentCategory = men };
            var accessories = new Category { Name = "Accessories", ParentCategory = women };

            return new List<Category>
            {
                men, women, kids, shoes, clothing, accessories
            };
        }

        private static IEnumerable<Product.Domain.Entities.Product> GetPreconfiguredProducts(IEnumerable<Category> categories)
        {
            var shoes = categories.First(c => c.Name == "Shoes");
            
            // Create sample products
            var products = new List<Product.Domain.Entities.Product>
            {
                new Product.Domain.Entities.Product
                {
                    Name = "Nike Air Force 1 '07",
                    Description = "The radiance lives on in the Nike Air Force 1 '07, the b-ball icon that puts a fresh spin on what you know best: crisp leather, bold colors and the perfect amount of flash to make you shine.",
                    Code = "CW2288-111",
                    Technology = "Air",
                    Gender = "Men",
                    BasePrice = 110.00m,
                    CategoryId = shoes.Id,
                    Category = shoes,
                    Variants = new List<ProductVariant>
                    {
                         new ProductVariant { Color = "White", Size = "8", Sku = "CW2288-111-8", InventoryQuantity = 100, CurrentPrice = 110.00m },
                         new ProductVariant { Color = "White", Size = "9", Sku = "CW2288-111-9", InventoryQuantity = 100, CurrentPrice = 110.00m },
                         new ProductVariant { Color = "White", Size = "10", Sku = "CW2288-111-10", InventoryQuantity = 100, CurrentPrice = 110.00m },
                         new ProductVariant { Color = "Black", Size = "8", Sku = "CW2288-001-8", InventoryQuantity = 50, CurrentPrice = 110.00m },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/b7d9211c-26e7-431a-ac24-b0540fb3c00f/air-force-1-07-mens-shoes-jBrhbr.png", IsMain = true },
                        new ProductImage { Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/3cc96f43-47b6-43cb-951d-d8f73bb2f912/air-force-1-07-mens-shoes-jBrhbr.png", IsMain = false }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Name = "Nike Air Max 90",
                    Description = "Nothing as fly, nothing as comfortable, nothing as proven. The Nike Air Max 90 stays true to its OG running roots with the iconic Waffle sole, stitched overlays and classic TPU accents.",
                    Code = "CN8490-100",
                    Technology = "Air Max",
                    Gender = "Men",
                    BasePrice = 130.00m,
                    CategoryId = shoes.Id,
                    Category = shoes,
                    Variants = new List<ProductVariant>
                    {
                         new ProductVariant { Color = "White/Wolf Grey/Black", Size = "8", Sku = "CN8490-100-8", InventoryQuantity = 80, CurrentPrice = 130.00m },
                         new ProductVariant { Color = "White/Wolf Grey/Black", Size = "9", Sku = "CN8490-100-9", InventoryQuantity = 80, CurrentPrice = 130.00m },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/wzitsrb4oucx9xm9ouwc/air-max-90-mens-shoes-6n3vKB.png", IsMain = true },
                         // Example: Linked to a variant (conceptually, though we need to link the ID after saving, or rely on EF navigation if configured. 
                         // Since ProductVariantId is foreign key, EF sets it if we nest it under Variant, but here Images are under Product. 
                         // We will leave it as Product level for now to avoid complexity with ID generation order, as Variants are new.)
                    }
                },
                 new Product.Domain.Entities.Product
                {
                    Name = "Nike Pegasus 40",
                    Description = "A springy ride for every run, the Peg's familiar, just-for-you feel returns to help you accomplish your goals.",
                    Code = "DV3853-101",
                    Technology = "Zoom Air",
                    Gender = "Men",
                    BasePrice = 130.00m,
                    CategoryId = shoes.Id,
                    Category = shoes,
                    Variants = new List<ProductVariant>
                    {
                         new ProductVariant { Color = "White/Coconut Milk/Volt/Black", Size = "9", Sku = "DV3853-101-9", InventoryQuantity = 120, CurrentPrice = 130.00m },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/8c60g1y6/pegasus-40-road-running-shoes-50g1y6.png", IsMain = true }
                    }
                }
            };

            return products;
        }
    }
}
