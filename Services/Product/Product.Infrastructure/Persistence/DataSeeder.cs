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
    /// DataSeeder with 100 realistic Nike products for testing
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
            // Seed categories - only add if they don't exist by ID
            var categories = GetPreconfiguredCategories().ToList();
            var existingCategoryIds = await _context.Categories
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var category in categories)
            {
                if (!existingCategoryIds.Contains(category.Id))
                {
                    await _context.Categories.AddAsync(category);
                }
            }
            await _context.SaveChangesAsync();

            // Seed products only if they don't already exist
            var productCount = await _context.Products.CountAsync();
            if (productCount == 0)
            {
                var products = GetPreconfiguredProducts();
                await _context.Products.AddRangeAsync(products);
                await _context.SaveChangesAsync();
            }

            await NormalizeSeedPricesAsync();
        }

        private const decimal LegacySeedPriceMultiplier = 25000m;
        private const decimal MinimumSeedPrice = 120000m;

        private async Task NormalizeSeedPricesAsync()
        {
            var products = await _context.Products
                .Include(p => p.Variants)
                .ToListAsync();

            var hasChanges = false;
            foreach (var product in products)
            {
                var normalizedBasePrice = NormalizeSeedPrice(product.BasePrice);
                if (product.BasePrice != normalizedBasePrice)
                {
                    product.BasePrice = normalizedBasePrice;
                    hasChanges = true;
                }

                foreach (var variant in product.Variants)
                {
                    var normalizedVariantPrice = NormalizeSeedPrice(variant.CurrentPrice);
                    if (variant.CurrentPrice == normalizedVariantPrice)
                    {
                        continue;
                    }

                    variant.CurrentPrice = normalizedVariantPrice;
                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        private static decimal NormalizeSeedPrice(decimal price)
        {
            if (price > 100000m)
            {
                return price;
            }

            var convertedPrice = price * LegacySeedPriceMultiplier;
            return convertedPrice >= MinimumSeedPrice ? convertedPrice : MinimumSeedPrice;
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
            var products = new List<Product.Domain.Entities.Product>();
            int productCounter = 1;
            int variantCounter = 1;

            // MEN'S SHOES (40 products)
            // Air Force 1 Collection (5 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 '07", "CW2288-111", ProductGender.Men, 110.00m, "Air", "The radiance lives on in the Nike Air Force 1 '07, the b-ball OG.", ShoesCategoryId, new[] { "White/White", "Black/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 Low", "CW2288-001", ProductGender.Men, 110.00m, "Air", "Classic basketball style meets modern comfort.", ShoesCategoryId, new[] { "Black/White", "White/Red" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 Mid", "CW2289-111", ProductGender.Men, 120.00m, "Air", "Mid-top version of the iconic Air Force 1.", ShoesCategoryId, new[] { "White/White", "Black/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 Shadow", "CI0919-100", ProductGender.Men, 130.00m, "Air", "Layered details on the classic AF1.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 LV8", "DM8315-100", ProductGender.Men, 115.00m, "Air", "AF1 with unique colorways.", ShoesCategoryId, new[] { "White/Multi" }, new[] { "8", "9", "10", "11", "12" }));

            // Air Max Collection (8 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 90", "CN8490-100", ProductGender.Men, 130.00m, "Air Max", "Nothing as fly, nothing as comfortable. The Nike Air Max 90 stays true to its OG running roots.", ShoesCategoryId, new[] { "White/Grey/Black", "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 270", "AH8050-100", ProductGender.Men, 150.00m, "Air Max 270", "Nike's biggest Air unit for all-day comfort.", ShoesCategoryId, new[] { "White/Black", "Triple Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max Plus", "DM2362-001", ProductGender.Men, 165.00m, "Tuned Air", "The OG with Tuned Air technology.", ShoesCategoryId, new[] { "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 97", "DV7421-001", ProductGender.Men, 175.00m, "Air Max 97", "Inspired by bullet trains and water ripples.", ShoesCategoryId, new[] { "Black/White", "Silver Bullet" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 2090", "DH4093-100", ProductGender.Men, 150.00m, "Air Max", "The next generation of Air Max.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 1", "DX1959-100", ProductGender.Men, 140.00m, "Air Max", "The original Air Max design.", ShoesCategoryId, new[] { "White/Red" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max Command", "629993-101", ProductGender.Men, 120.00m, "Air Max", "Classic Air Max comfort and style.", ShoesCategoryId, new[] { "White/Grey/Red" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max INTRLK Lite", "DM6441-100", ProductGender.Men, 135.00m, "Air Max", "Modern design with Air Max comfort.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));

            // Running Shoes (7 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Pegasus 40", "DV3853-101", ProductGender.Men, 130.00m, "Zoom Air", "A springy ride for every run.", ShoesCategoryId, new[] { "White/Black", "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Pegasus 39", "DV3852-100", ProductGender.Men, 120.00m, "Zoom Air", "Trusted performance, mile after mile.", ShoesCategoryId, new[] { "White/Grey" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike ZoomX Vaporfly NEXT% 2", "CU4111-100", ProductGender.Men, 250.00m, "ZoomX", "Elite racing shoe with carbon fiber plate.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike React Infinity Run Flyknit 3", "DR2665-100", ProductGender.Men, 160.00m, "React", "Help reduce injury and keep you running.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike ZoomX Invincible Run Flyknit 3", "DR2665-101", ProductGender.Men, 180.00m, "ZoomX", "Maximum cushioning for long runs.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Revolution 7", "DR6973-001", ProductGender.Men, 60.00m, "Standard", "Everyday running shoe.", ShoesCategoryId, new[] { "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Downshifter 12", "DN3371-002", ProductGender.Men, 65.00m, "Standard", "Reliable cushioning for your daily run.", ShoesCategoryId, new[] { "Black/White" }, new[] { "8", "9", "10", "11", "12" }));

            // Lifestyle/Retro Shoes (20 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Dunk Low Retro", "DD1391-100", ProductGender.Men, 115.00m, "Standard", "Created for the hardwood but taken to the streets.", ShoesCategoryId, new[] { "White/Black", "Panda" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Dunk High Retro", "DD1399-105", ProductGender.Men, 125.00m, "Standard", "High-top version of the iconic Dunk.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Blazer Mid '77 Vintage", "BQ6806-100", ProductGender.Men, 100.00m, "Standard", "Exposed foam tongue and vintage finish.", ShoesCategoryId, new[] { "White/Black", "White/Red" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Blazer Low '77 Vintage", "DA6364-101", ProductGender.Men, 90.00m, "Standard", "Low-top version of the classic Blazer.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Cortez", "DM4044-101", ProductGender.Men, 75.00m, "Standard", "The running shoe that started it all.", ShoesCategoryId, new[] { "White/Red/Blue", "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Waffle Debut", "DH9522-100", ProductGender.Men, 70.00m, "Standard", "Retro running style for everyday wear.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Killshot 2", "432997-111", ProductGender.Men, 90.00m, "Standard", "Classic tennis-inspired shoe.", ShoesCategoryId, new[] { "Sail/Navy" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike SB Dunk Low Pro", "BQ6817-101", ProductGender.Men, 110.00m, "Zoom Air", "Skateboarding version of the classic Dunk.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike SB Janoski+", "DM8417-100", ProductGender.Men, 95.00m, "Standard", "Modern comfort meets skate heritage.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Internationalist", "828041-017", ProductGender.Men, 85.00m, "Standard", "Vintage running classic.", ShoesCategoryId, new[] { "Grey/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Monarch IV", "415445-101", ProductGender.Men, 70.00m, "Air", "The ultimate dad shoe with Air cushioning.", ShoesCategoryId, new[] { "White/Navy" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Presto", "CT3550-100", ProductGender.Men, 130.00m, "Air", "T-shirt for your feet.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Huarache Run", "DH4439-102", ProductGender.Men, 110.00m, "Air", "Iconic neoprene upper and comfortable fit.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Tanjun", "812654-011", ProductGender.Men, 65.00m, "Standard", "Simple and comfortable everyday shoe.", ShoesCategoryId, new[] { "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Vision Low", "CD5463-100", ProductGender.Men, 70.00m, "Standard", "Classic court style.", ShoesCategoryId, new[] { "White/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Borough Low 2", "BQ5448-100", ProductGender.Men, 60.00m, "Standard", "Everyday court shoe.", ShoesCategoryId, new[] { "White/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Venture Runner", "CK2944-001", ProductGender.Men, 70.00m, "Standard", "Retro running style.", ShoesCategoryId, new[] { "Black/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Legacy", "CU4150-100", ProductGender.Men, 65.00m, "Standard", "Heritage tennis style.", ShoesCategoryId, new[] { "White/White" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike TC 7900", "DM9969-100", ProductGender.Men, 110.00m, "Standard", "Bold and chunky 90s style.", ShoesCategoryId, new[] { "White/Grey" }, new[] { "8", "9", "10", "11", "12" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Gamma Force", "DN8006-100", ProductGender.Men, 90.00m, "Air", "Retro court style with Air cushioning.", ShoesCategoryId, new[] { "White/Black" }, new[] { "8", "9", "10", "11", "12" }));

            // WOMEN'S SHOES (30 products)
            // Women's Air Max (8 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 270 Women's", "AH6789-100", ProductGender.Women, 150.00m, "Air Max 270", "Nike's biggest Air unit for women.", ShoesCategoryId, new[] { "White/Black", "Pink/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 90 Women's", "CN8490-102", ProductGender.Women, 130.00m, "Air Max", "Classic Air Max style for women.", ShoesCategoryId, new[] { "White/Pink", "Black/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 97 Women's", "DV7421-100", ProductGender.Women, 175.00m, "Air Max 97", "Sleek and stylish for women.", ShoesCategoryId, new[] { "White/Silver" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max INTRLK Lite Women's", "DM6441-100-W", ProductGender.Women, 135.00m, "Air Max", "Modern design with Air Max comfort.", ShoesCategoryId, new[] { "White/Black" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 1 Women's", "DX1959-100-W", ProductGender.Women, 140.00m, "Air Max", "The original Air Max design for women.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 2090 Women's", "DH4093-100-W", ProductGender.Women, 150.00m, "Air Max", "Next generation Air Max.", ShoesCategoryId, new[] { "White/Black" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max Plus Women's", "DM2362-001-W", ProductGender.Women, 165.00m, "Tuned Air", "Tuned Air technology for women.", ShoesCategoryId, new[] { "Black/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max Excee Women's", "CD5432-101", ProductGender.Women, 90.00m, "Air", "Modern take on the Air Max legacy.", ShoesCategoryId, new[] { "White/Black" }, new[] { "6", "7", "8", "9", "10" }));

            // Women's Running (6 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Pegasus 40 Women's", "DV3854-100", ProductGender.Women, 130.00m, "Zoom Air", "Women's version of the trusted runner.", ShoesCategoryId, new[] { "White/Pink", "Black/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike React Infinity Run Flyknit 3 Women's", "DR2666-100", ProductGender.Women, 160.00m, "React", "Designed to help reduce injury.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike ZoomX Invincible Run Flyknit 3 Women's", "DR2665-101-W", ProductGender.Women, 180.00m, "ZoomX", "Maximum cushioning for long runs.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Revolution 7 Women's", "DR6973-001-W", ProductGender.Women, 60.00m, "Standard", "Everyday running shoe for women.", ShoesCategoryId, new[] { "Black/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Downshifter 12 Women's", "DN3371-002-W", ProductGender.Women, 65.00m, "Standard", "Reliable cushioning for daily runs.", ShoesCategoryId, new[] { "Black/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Structure 25 Women's", "DJ7883-001", ProductGender.Women, 135.00m, "Zoom Air", "Supportive stability for runners.", ShoesCategoryId, new[] { "Black/White" }, new[] { "6", "7", "8", "9", "10" }));

            // Women's Lifestyle (16 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Dunk Low Women's", "DD1503-101", ProductGender.Women, 115.00m, "Standard", "Classic Dunk in women's sizing.", ShoesCategoryId, new[] { "White/Pink", "Panda" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Blazer Mid '77 Women's", "BQ6806-102", ProductGender.Women, 100.00m, "Standard", "Vintage basketball style for women.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Cortez Women's", "DM4044-102", ProductGender.Women, 75.00m, "Standard", "Classic Cortez style for women.", ShoesCategoryId, new[] { "White/Pink", "White/Black" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 '07 Women's", "DD8959-100", ProductGender.Women, 110.00m, "Air", "B-ball icon for women.", ShoesCategoryId, new[] { "White/White", "Black/Black" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 Shadow Women's", "DO7449-100", ProductGender.Women, 130.00m, "Air", "Bold design with layered details.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike TC 7900 Women's", "DM9969-100-W", ProductGender.Women, 110.00m, "Standard", "Bold and chunky 90s style.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike V2K Run Women's", "DH8696-100", ProductGender.Women, 120.00m, "Standard", "Y2K-inspired running style.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Gamma Force Women's", "DN8776-101", ProductGender.Women, 90.00m, "Air", "Retro court style with Air cushioning.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Full Force Low Women's", "DV1305-100", ProductGender.Women, 85.00m, "Air", "Classic court style for women.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Waffle One Women's", "DC2533-103", ProductGender.Women, 100.00m, "Standard", "Retro running with waffle outsole.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Tanjun Women's", "812655-011", ProductGender.Women, 65.00m, "Standard", "Simple and comfortable.", ShoesCategoryId, new[] { "Black/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Vision Low Women's", "CD5434-100", ProductGender.Women, 70.00m, "Standard", "Classic court style.", ShoesCategoryId, new[] { "White/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Legacy Women's", "CU4151-100", ProductGender.Women, 65.00m, "Standard", "Heritage tennis style.", ShoesCategoryId, new[] { "White/White" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Borough Low 2 Women's", "BQ5448-102", ProductGender.Women, 60.00m, "Standard", "Everyday court shoe.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Venture Runner Women's", "CK2948-100", ProductGender.Women, 70.00m, "Standard", "Retro running style.", ShoesCategoryId, new[] { "White/Pink" }, new[] { "6", "7", "8", "9", "10" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Wearallday Women's", "CJ1677-100", ProductGender.Women, 60.00m, "Standard", "All-day comfort.", ShoesCategoryId, new[] { "White/White" }, new[] { "6", "7", "8", "9", "10" }));

            // KIDS SHOES (15 products)
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 LE Kids", "DH2920-111", ProductGender.Kids, 70.00m, "Air", "Kid's version of the iconic Air Force 1.", ShoesCategoryId, new[] { "White/White", "Black/Black" }, new[] { "1Y", "2Y", "3Y", "4Y", "5Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Force 1 LV8 Kids", "DM8315-100-K", ProductGender.Kids, 75.00m, "Air", "Colorful AF1 for kids.", ShoesCategoryId, new[] { "White/Multi" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Revolution 7 Kids", "DR6973-001-K", ProductGender.Kids, 60.00m, "Standard", "Everyday running shoe for kids.", ShoesCategoryId, new[] { "Black/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Star Runner 4 Kids", "DM9051-001", ProductGender.Kids, 65.00m, "Standard", "Lightweight runner for active kids.", ShoesCategoryId, new[] { "Black/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Pegasus 40 Kids", "DV3854-400", ProductGender.Kids, 90.00m, "Zoom Air", "Kids version of the popular runner.", ShoesCategoryId, new[] { "Blue/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Dunk Low Kids", "DH9765-100", ProductGender.Kids, 85.00m, "Standard", "Classic Dunk for kids.", ShoesCategoryId, new[] { "White/Black", "Panda" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Blazer Mid '77 Kids", "DD1850-100", ProductGender.Kids, 75.00m, "Standard", "Vintage Blazer for kids.", ShoesCategoryId, new[] { "White/Black" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Borough Low 2 Kids", "BQ5451-100", ProductGender.Kids, 55.00m, "Standard", "Classic court style for kids.", ShoesCategoryId, new[] { "White/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 90 Kids", "CD6867-100", ProductGender.Kids, 100.00m, "Air Max", "Iconic Air Max 90 for kids.", ShoesCategoryId, new[] { "White/Grey/Black" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Air Max 270 Kids", "DQ8566-100", ProductGender.Kids, 110.00m, "Air Max 270", "Big Air cushioning for kids.", ShoesCategoryId, new[] { "White/Black" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Cortez Kids", "DH3328-100", ProductGender.Kids, 60.00m, "Standard", "Classic Cortez for kids.", ShoesCategoryId, new[] { "White/Red/Blue" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Tanjun Kids", "818381-100", ProductGender.Kids, 50.00m, "Standard", "Simple and comfortable everyday shoe.", ShoesCategoryId, new[] { "White/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Flex Runner 2 Kids", "DN7017-001", ProductGender.Kids, 55.00m, "Flex", "Flexible and lightweight for active kids.", ShoesCategoryId, new[] { "Black/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Downshifter 12 Kids", "DN3394-002", ProductGender.Kids, 60.00m, "Standard", "Reliable running shoe for kids.", ShoesCategoryId, new[] { "Black/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));
            products.Add(CreateShoeProduct(ref productCounter, ref variantCounter, "Nike Court Legacy Kids", "DA5380-100", ProductGender.Kids, 50.00m, "Standard", "Tennis-inspired style for kids.", ShoesCategoryId, new[] { "White/White" }, new[] { "3.5Y", "4Y", "5Y", "6Y" }));

            // CLOTHING (10 products)
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Sportswear Club Fleece Hoodie", "BV2654-010", ProductGender.Men, 55.00m, "Standard", "Classic pullover hoodie with soft fleece.", ClothingCategoryId, new[] { "Black/White", "Grey/White" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Sportswear Tech Fleece Hoodie", "CU4489-010", ProductGender.Men, 110.00m, "Tech Fleece", "Lightweight warmth with innovative Tech Fleece.", ClothingCategoryId, new[] { "Black/Black" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Dri-FIT Training T-Shirt", "AR4997-063", ProductGender.Men, 30.00m, "Dri-FIT", "Sweat-wicking performance t-shirt.", ClothingCategoryId, new[] { "Dark Grey Heather", "Black" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Sportswear Club Fleece Pants", "BV2737-063", ProductGender.Men, 55.00m, "Standard", "Comfortable fleece joggers.", ClothingCategoryId, new[] { "Grey Heather", "Black" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Pro Shorts", "BV5635-010", ProductGender.Men, 35.00m, "Dri-FIT", "Stretchy compression shorts for training.", ClothingCategoryId, new[] { "Black/White" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Sportswear Essential Fleece Hoodie Women's", "BV4116-063", ProductGender.Women, 55.00m, "Standard", "Soft fleece hoodie for women.", ClothingCategoryId, new[] { "Grey Heather", "Black" }, new[] { "XS", "S", "M", "L" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Swoosh Sports Bra", "BV3636-010", ProductGender.Women, 30.00m, "Dri-FIT", "Medium-support sports bra.", ClothingCategoryId, new[] { "Black/White" }, new[] { "XS", "S", "M", "L" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike One Women's Leggings", "DD0252-010", ProductGender.Women, 50.00m, "Dri-FIT", "High-waisted training leggings.", ClothingCategoryId, new[] { "Black/White" }, new[] { "XS", "S", "M", "L" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Dri-FIT Running Shorts", "CJ5453-010", ProductGender.Men, 30.00m, "Dri-FIT", "Lightweight running shorts.", ClothingCategoryId, new[] { "Black", "Navy" }, new[] { "S", "M", "L", "XL" }));
            products.Add(CreateClothingProduct(ref productCounter, ref variantCounter, "Nike Sportswear Club Crew", "BV2662-063", ProductGender.Men, 45.00m, "Standard", "Classic crewneck sweatshirt.", ClothingCategoryId, new[] { "Grey Heather", "Black" }, new[] { "S", "M", "L", "XL" }));

            // ACCESSORIES (5 products)
            products.Add(CreateAccessoryProduct(ref productCounter, ref variantCounter, "Nike Brasilia Training Backpack", "BA5954-010", ProductGender.Unisex, 40.00m, "Standard", "Spacious and durable training backpack.", AccessoriesCategoryId, new[] { "Black/White", "Navy/White" }));
            products.Add(CreateAccessoryProduct(ref productCounter, ref variantCounter, "Nike Brasilia Training Duffel Bag", "BA5957-010", ProductGender.Unisex, 50.00m, "Standard", "Large duffel bag for training gear.", AccessoriesCategoryId, new[] { "Black/White" }));
            products.Add(CreateAccessoryProduct(ref productCounter, ref variantCounter, "Nike Sportswear Heritage86 Cap", "AO8611-010", ProductGender.Unisex, 20.00m, "Standard", "Classic adjustable cap with Swoosh.", AccessoriesCategoryId, new[] { "Black", "White" }));
            products.Add(CreateAccessoryProduct(ref productCounter, ref variantCounter, "Nike Everyday Cushioned Training Socks (3 Pairs)", "SX7664-010", ProductGender.Unisex, 18.00m, "Dri-FIT", "Cushioned training socks.", AccessoriesCategoryId, new[] { "Black", "White" }));
            products.Add(CreateAccessoryProduct(ref productCounter, ref variantCounter, "Nike Elite Crew Basketball Socks", "SX7627-100", ProductGender.Unisex, 22.00m, "Dri-FIT", "Performance basketball socks.", AccessoriesCategoryId, new[] { "White/Black" }));

            return products;
        }

        private static Product.Domain.Entities.Product CreateShoeProduct(ref int productCounter, ref int variantCounter, string name, string code, ProductGender gender, decimal basePrice, string technology, string description, Guid categoryId, string[] colors, string[] sizes)
        {
                        var normalizedPrice = NormalizeSeedPrice(basePrice);
            var productId = Guid.Parse($"20{productCounter:D6}-0000-0000-0000-000000000000");
            productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var color in colors)
            {
                foreach (var size in sizes)
                {
                    var variantId = Guid.Parse($"21{variantCounter:D6}-0000-0000-0000-000000000000");
                    variantCounter++;

                    variants.Add(new ProductVariant
                    {
                        Id = variantId,
                        Color = color,
                        Size = size,
                        Sku = $"{code}-{size}-{color.Replace("/", "").Replace(" ", "")}",
                        CurrentPrice = normalizedPrice,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    });
                }
            }

            return new Product.Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = normalizedPrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = categoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = $"https://static.nike.com/a/images/t_default/{productId}.png",
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }

        private static Product.Domain.Entities.Product CreateClothingProduct(ref int productCounter, ref int variantCounter, string name, string code, ProductGender gender, decimal basePrice, string technology, string description, Guid categoryId, string[] colors, string[] sizes)
        {
                        var normalizedPrice = NormalizeSeedPrice(basePrice);
            var productId = Guid.Parse($"20{productCounter:D6}-0000-0000-0000-000000000000");
            productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var color in colors)
            {
                foreach (var size in sizes)
                {
                    var variantId = Guid.Parse($"21{variantCounter:D6}-0000-0000-0000-000000000000");
                    variantCounter++;

                    variants.Add(new ProductVariant
                    {
                        Id = variantId,
                        Color = color,
                        Size = size,
                        Sku = $"{code}-{size}-{color.Replace("/", "").Replace(" ", "")}",
                        CurrentPrice = normalizedPrice,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    });
                }
            }

            return new Product.Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = normalizedPrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = categoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = $"https://static.nike.com/a/images/t_default/{productId}.png",
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }

        private static Product.Domain.Entities.Product CreateAccessoryProduct(ref int productCounter, ref int variantCounter, string name, string code, ProductGender gender, decimal basePrice, string technology, string description, Guid categoryId, string[] colors)
        {
                        var normalizedPrice = NormalizeSeedPrice(basePrice);
            var productId = Guid.Parse($"20{productCounter:D6}-0000-0000-0000-000000000000");
            productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var color in colors)
            {
                var variantId = Guid.Parse($"21{variantCounter:D6}-0000-0000-0000-000000000000");
                variantCounter++;

                variants.Add(new ProductVariant
                {
                    Id = variantId,
                    Color = color,
                    Size = "One Size",
                    Sku = $"{code}-OS-{color.Replace("/", "").Replace(" ", "")}",
                    CurrentPrice = normalizedPrice,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                });
            }

            return new Product.Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = normalizedPrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = categoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = $"https://static.nike.com/a/images/t_default/{productId}.png",
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }
    }
}



