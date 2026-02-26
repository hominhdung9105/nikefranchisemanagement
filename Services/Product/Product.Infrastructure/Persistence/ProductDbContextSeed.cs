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
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                    Name = "Nike Dunk Low Retro",
                    Description = "Created for the hardwood but taken to the streets, the Dunk Low Retro returns with crisp overlays and classic team colors.",
                    Code = "DD1391-100",
                    Technology = "Standard",
                    Gender = ProductGender.Men,
                    BasePrice = 115.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000008"), Color = "White/Black", Size = "8", Sku = "DD1391-100-8", CurrentPrice = 115.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000009"), Color = "White/Black", Size = "9", Sku = "DD1391-100-9", CurrentPrice = 115.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/c536fb7c-03bd-4709-b1f4-d4ad45e0e26b/dunk-low-retro-mens-shoes-5ZSTVX.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                    Name = "Nike Blazer Mid '77 Vintage",
                    Description = "In the '70s, Nike was the new shoe on the block. So new that we were still breaking things. The Blazer Mid '77 Vintage delivers a classic look with exposed foam on the tongue and vintage finish.",
                    Code = "BQ6806-100",
                    Technology = "Standard",
                    Gender = ProductGender.Men,
                    BasePrice = 100.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000010"), Color = "White/Black", Size = "8", Sku = "BQ6806-100-8", CurrentPrice = 100.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000011"), Color = "White/Black", Size = "9", Sku = "BQ6806-100-9", CurrentPrice = 100.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/9e01dd01-87e1-4c5d-b8e7-69e5b9ecc9c7/blazer-mid-77-vintage-mens-shoes-nw30B2.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                    Name = "Nike Sportswear Club Fleece",
                    Description = "The Nike Sportswear Club Fleece Hoodie is a classic, comfortable pullover made from soft fleece that's smooth on the outside and plush on the inside.",
                    Code = "BV2654-010",
                    Technology = "Standard",
                    Gender = ProductGender.Men,
                    BasePrice = 55.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ClothingCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000012"), Color = "Black/White", Size = "M", Sku = "BV2654-010-M", CurrentPrice = 55.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000013"), Color = "Black/White", Size = "L", Sku = "BV2654-010-L", CurrentPrice = 55.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/63c23989-aed8-4d25-b76d-6e641f1e5bc9/sportswear-club-fleece-pullover-hoodie-HGBC5X.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                    Name = "Nike Dri-FIT T-Shirt",
                    Description = "The Nike Dri-FIT T-Shirt delivers a soft feel, sweat-wicking performance and great range of motion to get you through your workout in total comfort.",
                    Code = "AR4997-063",
                    Technology = "Dri-FIT",
                    Gender = ProductGender.Men,
                    BasePrice = 30.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ClothingCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000014"), Color = "Dark Grey Heather", Size = "M", Sku = "AR4997-063-M", CurrentPrice = 30.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000015"), Color = "Dark Grey Heather", Size = "L", Sku = "AR4997-063-L", CurrentPrice = 30.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/f64a6dc7-5c3b-4e1f-bdfe-6bb0e2f00e9b/dri-fit-mens-fitness-t-shirt-NQqTPj.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000008"),
                    Name = "Nike Air Max 270",
                    Description = "The Nike Air Max 270 takes the biggest leap forward in Air technology with a large volume Air unit for cushioning comfort that lasts all day.",
                    Code = "AH8050-100",
                    Technology = "Air Max 270",
                    Gender = ProductGender.Women,
                    BasePrice = 150.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000016"), Color = "White/Black", Size = "7", Sku = "AH8050-100-7", CurrentPrice = 150.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000017"), Color = "White/Black", Size = "8", Sku = "AH8050-100-8", CurrentPrice = 150.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/i1-e143e49f-592b-4785-97c8-21e17ba95e15/air-max-270-womens-shoes-Pg8LlG.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000009"),
                    Name = "Nike Brasilia Training Backpack",
                    Description = "The spacious and durable Nike Brasilia Backpack features a large main compartment, zippered side pockets and padded shoulder straps for comfortable carrying.",
                    Code = "BA5954-010",
                    Technology = "Standard",
                    Gender = ProductGender.Unisex,
                    BasePrice = 40.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = AccessoriesCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000018"), Color = "Black", Size = "Medium", Sku = "BA5954-010-M", CurrentPrice = 40.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/bce7d215-8c1f-42f7-af90-1d20d9ffbcca/brasilia-training-backpack-9xl-medium-33l-mJH8Fh.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                },
                new Product.Domain.Entities.Product
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000010"),
                    Name = "Nike Pro Shorts",
                    Description = "The Nike Pro Shorts are made from stretchy, sweat-wicking fabric that helps you stay dry and comfortable during your toughest workouts.",
                    Code = "BV5635-010",
                    Technology = "Dri-FIT",
                    Gender = ProductGender.Men,
                    BasePrice = 35.00m,
                    Status = ProductStatus.Active,
                    CreatedDate = DateTime.UtcNow,
                    CategoryMappings = new List<ProductCategoryMapping>
                    {
                        new ProductCategoryMapping { CategoryId = ClothingCategoryId }
                    },
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000019"), Color = "Black/White", Size = "M", Sku = "BV5635-010-M", CurrentPrice = 35.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                        new ProductVariant { Id = Guid.Parse("21000000-0000-0000-0000-000000000020"), Color = "Black/White", Size = "L", Sku = "BV5635-010-L", CurrentPrice = 35.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                    },
                    Images = new List<ProductImage>
                    {
                        new ProductImage { Id = Guid.NewGuid(), Url = "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/f79fc948-8d86-46c2-9fc2-ec588ac0f31c/pro-mens-9-shorts-W58hBf.png", IsMain = true, SortOrder = 0, CreatedDate = DateTime.UtcNow }
                    }
                }
            };

            return products;
        }
    }
}
