using Product.Domain.Entities;
using Product.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Product.Infrastructure.Persistence
{
    /// <summary>
    /// Generates ~100 realistic Nike products with variants for testing
    /// </summary>
    public static class ProductDataGenerator
    {
        private static readonly Guid ShoesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000004");
        private static readonly Guid ClothingCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000005");
        private static readonly Guid AccessoriesCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000006");

        private static int _productCounter = 1;
        private static int _variantCounter = 1;

        public static IEnumerable<Domain.Entities.Product> GenerateProducts()
        {
            var products = new List<Domain.Entities.Product>();

            // MEN'S SHOES (35 products)
            products.AddRange(GenerateMensShoes());

            // WOMEN'S SHOES (25 products)
            products.AddRange(GenerateWomensShoes());

            // KIDS SHOES (15 products)
            products.AddRange(GenerateKidsShoes());

            // MEN'S CLOTHING (15 products)
            products.AddRange(GenerateMensClothing());

            // WOMEN'S CLOTHING (10 products)
            products.AddRange(GenerateWomensClothing());

            // ACCESSORIES (5 products)
            products.AddRange(GenerateAccessories());

            return products;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateMensShoes()
        {
            var shoes = new List<Domain.Entities.Product>();

            // Air Force 1 Collection (5 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 '07", "CW2288-111", ProductGender.Men, 110.00m, "Air",
                "The radiance lives on in the Nike Air Force 1 '07, the b-ball OG.",
                new[] { ("White/White", 110.00m), ("Black/Black", 110.00m), ("White/Black", 110.00m) },
                "https://static.nike.com/a/images/t_PDP_1728_v1/f_auto,q_auto:eco/b7d9211c-26e7-431a-ac24-b0540fb3c00f/air-force-1-07-mens-shoes-jBrhbr.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 Low", "CW2288-001", ProductGender.Men, 110.00m, "Air",
                "Classic basketball style meets modern comfort.",
                new[] { ("Black/White", 110.00m), ("White/Red", 115.00m) },
                "https://static.nike.com/a/images/t_default/i1-665bcb40-c1a1-485e-8d50-c321a8a33e36/air-force-1-07-mens-shoes-jBrhbr.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 Mid", "CW2289-111", ProductGender.Men, 120.00m, "Air",
                "Mid-top version of the iconic Air Force 1.",
                new[] { ("White/White", 120.00m), ("Black/Black", 120.00m) },
                "https://static.nike.com/a/images/t_default/i1-8e7d0b29-65f4-4d85-8f4c-7b13c02f3d7d/air-force-1-mid-07-mens-shoes-WJWCpD.png"
            ));

            // Air Max Collection (8 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Air Max 90", "CN8490-100", ProductGender.Men, 130.00m, "Air Max",
                "Nothing as fly, nothing as comfortable. The Nike Air Max 90 stays true to its OG running roots.",
                new[] { ("White/Grey/Black", 130.00m), ("Black/White", 130.00m), ("Triple White", 135.00m) },
                "https://static.nike.com/a/images/t_default/wzitsrb4oucx9xm9ouwc/air-max-90-mens-shoes-6n3vKB.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 270", "AH8050-100", ProductGender.Men, 150.00m, "Air Max 270",
                "Nike's biggest Air unit for all-day comfort.",
                new[] { ("White/Black", 150.00m), ("Triple Black", 150.00m), ("White/Blue", 155.00m) },
                "https://static.nike.com/a/images/t_default/i1-e143e49f-592b-4785-97c8-21e17ba95e15/air-max-270-mens-shoes-KkLcGR.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max Plus", "DM2362-001", ProductGender.Men, 165.00m, "Tuned Air",
                "The OG with Tuned Air technology.",
                new[] { ("Black/White", 165.00m), ("Triple Black", 165.00m) },
                "https://static.nike.com/a/images/t_default/dc25a4d3-d4b5-4b14-ba0e-d6de7e53a0f3/air-max-plus-mens-shoes-RMqh2j.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 97", "DV7421-001", ProductGender.Men, 175.00m, "Air Max 97",
                "Inspired by bullet trains and water ripples.",
                new[] { ("Black/White", 175.00m), ("Silver Bullet", 180.00m) },
                "https://static.nike.com/a/images/t_default/af1e6e4c-6176-443b-b19f-e0b47c1a887b/air-max-97-mens-shoes-22DbGV.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 2090", "DH4093-100", ProductGender.Men, 150.00m, "Air Max",
                "The next generation of Air Max.",
                new[] { ("White/Black", 150.00m), ("Black/Volt", 150.00m) },
                "https://static.nike.com/a/images/t_default/df3a9eea-f3e9-4de8-a0cd-5f3f2fb7f8f8/air-max-2090-mens-shoes-qTvzNZ.png"
            ));

            // Running Shoes (8 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Pegasus 40", "DV3853-101", ProductGender.Men, 130.00m, "Zoom Air",
                "A springy ride for every run.",
                new[] { ("White/Black", 130.00m), ("Black/White", 130.00m), ("Blue/White", 135.00m) },
                "https://static.nike.com/a/images/t_default/8c60g1y6/pegasus-40-road-running-shoes-50g1y6.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Pegasus 39", "DV3852-100", ProductGender.Men, 120.00m, "Zoom Air",
                "Trusted performance, mile after mile.",
                new[] { ("White/Grey", 120.00m), ("Black/Red", 120.00m) },
                "https://static.nike.com/a/images/t_default/d14df8c5-c419-48c8-af0e-de4e3d5ad2f3/pegasus-39-road-running-shoes-JTgfJF.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike ZoomX Vaporfly NEXT% 2", "CU4111-100", ProductGender.Men, 250.00m, "ZoomX",
                "Elite racing shoe with carbon fiber plate.",
                new[] { ("White/Black", 250.00m), ("Volt/Black", 250.00m) },
                "https://static.nike.com/a/images/t_default/acff4e73-a013-4d4f-a5aa-c61c04cf92cf/zoomx-vaporfly-next-2-road-racing-shoes-RLhNMD.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike React Infinity Run Flyknit 3", "DR2665-100", ProductGender.Men, 160.00m, "React",
                "Help reduce injury and keep you running.",
                new[] { ("White/Black", 160.00m), ("Black/White", 160.00m) },
                "https://static.nike.com/a/images/t_default/87f5bb1f-a2d0-4e5d-9e4b-f3f5b9b8e7e7/react-infinity-run-flyknit-3-road-running-shoes-XMxfJj.png"
            ));

            // Lifestyle/Retro Shoes (14 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Dunk Low Retro", "DD1391-100", ProductGender.Men, 115.00m, "Standard",
                "Created for the hardwood but taken to the streets.",
                new[] { ("White/Black", 115.00m), ("Panda", 115.00m), ("White/Red", 120.00m) },
                "https://static.nike.com/a/images/t_default/c536fb7c-03bd-4709-b1f4-d4ad45e0e26b/dunk-low-retro-mens-shoes-5ZSTVX.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Dunk High Retro", "DD1399-105", ProductGender.Men, 125.00m, "Standard",
                "High-top version of the iconic Dunk.",
                new[] { ("White/Black", 125.00m), ("Black/White", 125.00m) },
                "https://static.nike.com/a/images/t_default/7c5b4c83-b4c6-4e5e-9e5e-7e5e7e5e7e5e/dunk-high-retro-mens-shoes-ppHKMD.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Blazer Mid '77 Vintage", "BQ6806-100", ProductGender.Men, 100.00m, "Standard",
                "Exposed foam tongue and vintage finish.",
                new[] { ("White/Black", 100.00m), ("Black/White", 100.00m), ("White/Red", 105.00m) },
                "https://static.nike.com/a/images/t_default/9e01dd01-87e1-4c5d-b8e7-69e5b9ecc9c7/blazer-mid-77-vintage-mens-shoes-nw30B2.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Blazer Low '77 Vintage", "DA6364-101", ProductGender.Men, 90.00m, "Standard",
                "Low-top version of the classic Blazer.",
                new[] { ("White/Black", 90.00m), ("White/Navy", 90.00m) },
                "https://static.nike.com/a/images/t_default/f6c7c7c7-c7c7-c7c7-c7c7-c7c7c7c7c7c7/blazer-low-77-vintage-mens-shoes-PDBzNb.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Cortez", "DM4044-101", ProductGender.Men, 75.00m, "Standard",
                "The running shoe that started it all.",
                new[] { ("White/Red/Blue", 75.00m), ("White/Black", 75.00m), ("Black/White", 75.00m) },
                "https://static.nike.com/a/images/t_default/e6e6e6e6-e6e6-e6e6-e6e6-e6e6e6e6e6e6/cortez-mens-shoe-jZMPbx.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Waffle Debut", "DH9522-100", ProductGender.Men, 70.00m, "Standard",
                "Retro running style for everyday wear.",
                new[] { ("White/Black", 70.00m), ("Navy/White", 70.00m) },
                "https://static.nike.com/a/images/t_default/d9d9d9d9-d9d9-d9d9-d9d9-d9d9d9d9d9d9/waffle-debut-mens-shoes-w0jMw3.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Killshot 2", "432997-111", ProductGender.Men, 90.00m, "Standard",
                "Classic tennis-inspired shoe.",
                new[] { ("Sail/Navy", 90.00m) },
                "https://static.nike.com/a/images/t_default/acacac-acac-acac-acac-acacacacac/killshot-2-leather-mens-shoe-TFfLDJ.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike SB Dunk Low Pro", "BQ6817-101", ProductGender.Men, 110.00m, "Zoom Air",
                "Skateboarding version of the classic Dunk.",
                new[] { ("White/Black", 110.00m), ("Black/White", 110.00m) },
                "https://static.nike.com/a/images/t_default/c5c5c5c5-c5c5-c5c5-c5c5-c5c5c5c5c5c5/sb-dunk-low-pro-skate-shoes-9J0t6B.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike SB Janoski+", "DM8417-100", ProductGender.Men, 95.00m, "Standard",
                "Modern comfort meets skate heritage.",
                new[] { ("White/Black", 95.00m), ("Black/Gum", 95.00m) },
                "https://static.nike.com/a/images/t_default/f4f4f4f4-f4f4-f4f4-f4f4-f4f4f4f4f4f4/sb-janoski-plus-skate-shoes-7l5t6B.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Internationalist", "828041-017", ProductGender.Men, 85.00m, "Standard",
                "Vintage running classic.",
                new[] { ("Grey/Black", 85.00m), ("Navy/White", 85.00m) },
                "https://static.nike.com/a/images/t_default/b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3/internationalist-mens-shoe-sY9brr.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Monarch IV", "415445-101", ProductGender.Men, 70.00m, "Air",
                "The ultimate dad shoe with Air cushioning.",
                new[] { ("White/Navy", 70.00m), ("Black/Black", 70.00m) },
                "https://static.nike.com/a/images/t_default/a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1/air-monarch-iv-mens-training-shoe-7lh5LW.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max Command", "629993-101", ProductGender.Men, 120.00m, "Air Max",
                "Classic Air Max comfort and style.",
                new[] { ("White/Grey/Red", 120.00m), ("Black/White", 120.00m) },
                "https://static.nike.com/a/images/t_default/e2e2e2e2-e2e2-e2e2-e2e2-e2e2e2e2e2e2/air-max-command-mens-shoe-r0TfRv.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Presto", "CT3550-100", ProductGender.Men, 130.00m, "Air",
                "T-shirt for your feet.",
                new[] { ("White/Black", 130.00m), ("Triple Black", 130.00m) },
                "https://static.nike.com/a/images/t_default/d4d4d4d4-d4d4-d4d4-d4d4-d4d4d4d4d4d4/air-presto-mens-shoe-JHPpZX.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Huarache Run", "DH4439-102", ProductGender.Men, 110.00m, "Air",
                "Iconic neoprene upper and comfortable fit.",
                new[] { ("White/Black", 110.00m), ("Triple Black", 110.00m) },
                "https://static.nike.com/a/images/t_default/f5f5f5f5-f5f5-f5f5-f5f5-f5f5f5f5f5f5/air-huarache-mens-shoes-RjhmhJ.png"
            ));

            return shoes;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateWomensShoes()
        {
            var shoes = new List<Domain.Entities.Product>();

            // Women's Air Max Collection (8 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Air Max 270 Women's", "AH6789-100", ProductGender.Women, 150.00m, "Air Max 270",
                "Nike's biggest Air unit for women.",
                new[] { ("White/Black", 150.00m), ("Pink/White", 155.00m), ("Black/Pink", 150.00m) },
                "https://static.nike.com/a/images/t_default/i1-e143e49f-592b-4785-97c8-21e17ba95e15/air-max-270-womens-shoes-Pg8LlG.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 90 Women's", "CN8490-102", ProductGender.Women, 130.00m, "Air Max",
                "Classic Air Max style for women.",
                new[] { ("White/Pink", 130.00m), ("Black/White", 130.00m), ("Triple White", 135.00m) },
                "https://static.nike.com/a/images/t_default/w1w1w1w1-w1w1-w1w1-w1w1-w1w1w1w1w1w1/air-max-90-womens-shoes-LkHh9K.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 97 Women's", "DV7421-100", ProductGender.Women, 175.00m, "Air Max 97",
                "Sleek and stylish for women.",
                new[] { ("White/Silver", 175.00m), ("Pink/White", 180.00m) },
                "https://static.nike.com/a/images/t_default/w2w2w2w2-w2w2-w2w2-w2w2-w2w2w2w2w2w2/air-max-97-womens-shoes-31JDD0.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max INTRLK Lite", "DM6441-100", ProductGender.Women, 135.00m, "Air Max",
                "Modern design with Air Max comfort.",
                new[] { ("White/Black", 135.00m), ("Pink/White", 140.00m) },
                "https://static.nike.com/a/images/t_default/w3w3w3w3-w3w3-w3w3-w3w3-w3w3w3w3w3w3/air-max-intrlk-lite-womens-shoes-bLH4p8.png"
            ));

            // Women's Running Shoes (6 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Pegasus 40 Women's", "DV3854-100", ProductGender.Women, 130.00m, "Zoom Air",
                "Women's version of the trusted runner.",
                new[] { ("White/Pink", 130.00m), ("Black/White", 130.00m), ("Pink/Purple", 135.00m) },
                "https://static.nike.com/a/images/t_default/w4w4w4w4-w4w4-w4w4-w4w4-w4w4w4w4w4w4/pegasus-40-womens-road-running-shoes-l4dGQZ.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike React Infinity Run Flyknit 3 Women's", "DR2666-100", ProductGender.Women, 160.00m, "React",
                "Designed to help reduce injury.",
                new[] { ("White/Pink", 160.00m), ("Black/Pink", 160.00m) },
                "https://static.nike.com/a/images/t_default/w5w5w5w5-w5w5-w5w5-w5w5-w5w5w5w5w5w5/react-infinity-run-flyknit-3-womens-road-running-shoes-qfVjNb.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike ZoomX Invincible Run Flyknit 3 Women's", "DR2665-101", ProductGender.Women, 180.00m, "ZoomX",
                "Maximum cushioning for long runs.",
                new[] { ("White/Pink", 180.00m), ("Pink/Black", 180.00m) },
                "https://static.nike.com/a/images/t_default/w6w6w6w6-w6w6-w6w6-w6w6-w6w6w6w6w6w6/zoomx-invincible-run-flyknit-3-womens-road-running-shoes-lRfbDS.png"
            ));

            // Women's Lifestyle Shoes (11 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Dunk Low Women's", "DD1503-101", ProductGender.Women, 115.00m, "Standard",
                "Classic Dunk in women's sizing.",
                new[] { ("White/Pink", 115.00m), ("Panda", 115.00m), ("Pink/White", 120.00m) },
                "https://static.nike.com/a/images/t_default/w7w7w7w7-w7w7-w7w7-w7w7-w7w7w7w7w7w7/dunk-low-womens-shoes-sFSDkF.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Blazer Mid '77 Women's", "BQ6806-102", ProductGender.Women, 100.00m, "Standard",
                "Vintage basketball style for women.",
                new[] { ("White/Pink", 100.00m), ("Black/White", 100.00m), ("Pink/White", 105.00m) },
                "https://static.nike.com/a/images/t_default/w8w8w8w8-w8w8-w8w8-w8w8-w8w8w8w8w8w8/blazer-mid-77-vintage-womens-shoes-N52B5K.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Cortez Women's", "DM4044-102", ProductGender.Women, 75.00m, "Standard",
                "Classic Cortez style for women.",
                new[] { ("White/Pink", 75.00m), ("White/Black", 75.00m), ("Pink/White", 75.00m) },
                "https://static.nike.com/a/images/t_default/w9w9w9w9-w9w9-w9w9-w9w9-w9w9w9w9w9w9/cortez-womens-shoe-kT7k8w.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 '07 Women's", "DD8959-100", ProductGender.Women, 110.00m, "Air",
                "B-ball icon for women.",
                new[] { ("White/White", 110.00m), ("Black/Black", 110.00m), ("White/Pink", 115.00m) },
                "https://static.nike.com/a/images/t_default/w10w10-w10-w10-w10-w10w10w10w10/air-force-1-07-womens-shoe-b19lqD.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 Shadow Women's", "DO7449-100", ProductGender.Women, 130.00m, "Air",
                "Bold design with layered details.",
                new[] { ("White/Pink", 130.00m), ("Pastel Mix", 135.00m) },
                "https://static.nike.com/a/images/t_default/w11w11-w11-w11-w11-w11w11w11w11/air-force-1-shadow-womens-shoes-KzDt0F.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 1 Women's", "DX1959-100", ProductGender.Women, 140.00m, "Air Max",
                "The original Air Max design for women.",
                new[] { ("White/Pink", 140.00m), ("Pink/White", 145.00m) },
                "https://static.nike.com/a/images/t_default/w12w12-w12-w12-w12-w12w12w12w12/air-max-1-womens-shoes-p5KXKj.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike TC 7900 Women's", "DM9969-100", ProductGender.Women, 110.00m, "Standard",
                "Bold and chunky 90s style.",
                new[] { ("White/Pink", 110.00m), ("Grey/Purple", 110.00m) },
                "https://static.nike.com/a/images/t_default/w13w13-w13-w13-w13-w13w13w13w13/tc-7900-womens-shoes-qKWsJH.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike V2K Run Women's", "DH8696-100", ProductGender.Women, 120.00m, "Standard",
                "Y2K-inspired running style.",
                new[] { ("White/Pink", 120.00m), ("Silver/Pink", 125.00m) },
                "https://static.nike.com/a/images/t_default/w14w14-w14-w14-w14-w14w14w14w14/v2k-run-womens-shoes-VCh9RW.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Gamma Force Women's", "DN8776-101", ProductGender.Women, 90.00m, "Air",
                "Retro court style with Air cushioning.",
                new[] { ("White/Pink", 90.00m), ("White/Mint", 90.00m) },
                "https://static.nike.com/a/images/t_default/w15w15-w15-w15-w15-w15w15w15w15/gamma-force-womens-shoes-wXrnHR.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Full Force Low Women's", "DV1305-100", ProductGender.Women, 85.00m, "Air",
                "Classic court style for women.",
                new[] { ("White/Pink", 85.00m), ("White/Black", 85.00m) },
                "https://static.nike.com/a/images/t_default/w16w16-w16-w16-w16-w16w16w16w16/full-force-low-womens-shoes-rNsN3h.png"
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Waffle One Women's", "DC2533-103", ProductGender.Women, 100.00m, "Standard",
                "Retro running with waffle outsole.",
                new[] { ("White/Pink", 100.00m), ("Coconut Milk", 100.00m) },
                "https://static.nike.com/a/images/t_default/w17w17-w17-w17-w17-w17w17w17w17/waffle-one-womens-shoes-zT7Dx7.png"
            ));

            return shoes;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateKidsShoes()
        {
            var shoes = new List<Domain.Entities.Product>();

            // Kids Air Force 1 Collection (3 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 LE Kids", "DH2920-111", ProductGender.Kids, 70.00m, "Air",
                "Kid's version of the iconic Air Force 1.",
                new[] { ("White/White", 70.00m), ("Black/Black", 70.00m) },
                "https://static.nike.com/a/images/t_default/k1k1k1k1-k1k1-k1k1-k1k1-k1k1k1k1k1k1/force-1-le-older-kids-shoes-3b3pdb.png",
                new[] { "1Y", "2Y", "3Y", "4Y", "5Y", "6Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Force 1 LV8 Kids", "DM8315-100", ProductGender.Kids, 75.00m, "Air",
                "Colorful AF1 for kids.",
                new[] { ("White/Multi", 75.00m), ("Black/White", 75.00m) },
                "https://static.nike.com/a/images/t_default/k2k2k2k2-k2k2-k2k2-k2k2-k2k2k2k2k2k2/air-force-1-lv8-older-kids-shoes-vWK7kD.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            // Kids Running Shoes (4 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Revolution 7 Kids", "DR6973-001", ProductGender.Kids, 60.00m, "Standard",
                "Everyday running shoe for kids.",
                new[] { ("Black/White", 60.00m), ("Blue/White", 60.00m) },
                "https://static.nike.com/a/images/t_default/k3k3k3k3-k3k3-k3k3-k3k3-k3k3k3k3k3k3/revolution-7-older-kids-road-running-shoes-LGv9Tv.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Star Runner 4 Kids", "DM9051-001", ProductGender.Kids, 65.00m, "Standard",
                "Lightweight runner for active kids.",
                new[] { ("Black/White", 65.00m), ("Pink/White", 65.00m) },
                "https://static.nike.com/a/images/t_default/k4k4k4k4-k4k4-k4k4-k4k4-k4k4k4k4k4k4/star-runner-4-older-kids-road-running-shoes-DDQ9MH.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Pegasus 40 Kids", "DV3854-400", ProductGender.Kids, 90.00m, "Zoom Air",
                "Kids version of the popular runner.",
                new[] { ("Blue/White", 90.00m), ("Black/Pink", 90.00m) },
                "https://static.nike.com/a/images/t_default/k5k5k5k5-k5k5-k5k5-k5k5-k5k5k5k5k5k5/pegasus-40-older-kids-road-running-shoes-hMKLJn.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            // Kids Lifestyle (8 variants)
            shoes.Add(CreateShoeProduct(
                "Nike Dunk Low Kids", "DH9765-100", ProductGender.Kids, 85.00m, "Standard",
                "Classic Dunk for kids.",
                new[] { ("White/Black", 85.00m), ("Panda", 85.00m), ("Pink/White", 90.00m) },
                "https://static.nike.com/a/images/t_default/k6k6k6k6-k6k6-k6k6-k6k6-k6k6k6k6k6k6/dunk-low-older-kids-shoes-DnF0Ts.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Blazer Mid '77 Kids", "DD1850-100", ProductGender.Kids, 75.00m, "Standard",
                "Vintage Blazer for kids.",
                new[] { ("White/Black", 75.00m), ("White/Red", 75.00m) },
                "https://static.nike.com/a/images/t_default/k7k7k7k7-k7k7-k7k7-k7k7-k7k7k7k7k7k7/blazer-mid-77-older-kids-shoes-xJsZVq.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Court Borough Low 2 Kids", "BQ5451-100", ProductGender.Kids, 55.00m, "Standard",
                "Classic court style for kids.",
                new[] { ("White/White", 55.00m), ("Black/White", 55.00m) },
                "https://static.nike.com/a/images/t_default/k8k8k8k8-k8k8-k8k8-k8k8-k8k8k8k8k8k8/court-borough-low-2-older-kids-shoe-CV7gWL.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 90 Kids", "CD6867-100", ProductGender.Kids, 100.00m, "Air Max",
                "Iconic Air Max 90 for kids.",
                new[] { ("White/Grey/Black", 100.00m), ("Triple White", 100.00m) },
                "https://static.nike.com/a/images/t_default/k9k9k9k9-k9k9-k9k9-k9k9-k9k9k9k9k9k9/air-max-90-older-kids-shoe-0RPlXh.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Air Max 270 Kids", "DQ8566-100", ProductGender.Kids, 110.00m, "Air Max 270",
                "Big Air cushioning for kids.",
                new[] { ("White/Black", 110.00m), ("Pink/White", 115.00m) },
                "https://static.nike.com/a/images/t_default/k10k10-k10-k10-k10-k10k10k10k10/air-max-270-older-kids-shoes-DnlP3V.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Cortez Kids", "DH3328-100", ProductGender.Kids, 60.00m, "Standard",
                "Classic Cortez for kids.",
                new[] { ("White/Red/Blue", 60.00m), ("White/Black", 60.00m) },
                "https://static.nike.com/a/images/t_default/k11k11-k11-k11-k11-k11k11k11k11/cortez-older-kids-shoe-TTMmwr.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Tanjun Kids", "818381-100", ProductGender.Kids, 50.00m, "Standard",
                "Simple and comfortable everyday shoe.",
                new[] { ("White/White", 50.00m), ("Black/White", 50.00m) },
                "https://static.nike.com/a/images/t_default/k12k12-k12-k12-k12-k12k12k12k12/tanjun-older-kids-shoe-Px2KVC.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            shoes.Add(CreateShoeProduct(
                "Nike Flex Runner 2 Kids", "DN7017-001", ProductGender.Kids, 55.00m, "Flex",
                "Flexible and lightweight for active kids.",
                new[] { ("Black/White", 55.00m), ("Pink/White", 55.00m) },
                "https://static.nike.com/a/images/t_default/k13k13-k13-k13-k13-k13k13k13k13/flex-runner-2-older-kids-road-running-shoes-R8TdKZ.png",
                new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
            ));

            return shoes;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateMensClothing()
        {
            var clothing = new List<Domain.Entities.Product>();

            // Hoodies & Sweatshirts (5 items)
            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Club Fleece Hoodie", "BV2654-010", ProductGender.Men, 55.00m, "Standard",
                "Classic pullover hoodie with soft fleece.",
                new[] { ("Black/White", 55.00m), ("Grey/White", 55.00m), ("Navy/White", 55.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Tech Fleece Hoodie", "CU4489-010", ProductGender.Men, 110.00m, "Tech Fleece",
                "Lightweight warmth with innovative Tech Fleece.",
                new[] { ("Black/Black", 110.00m), ("Grey/Black", 115.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Club Crew", "BV2662-063", ProductGender.Men, 45.00m, "Standard",
                "Classic crewneck sweatshirt.",
                new[] { ("Grey Heather", 45.00m), ("Black", 45.00m), ("Navy", 45.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            // T-Shirts (5 items)
            clothing.Add(CreateClothingProduct(
                "Nike Dri-FIT Training T-Shirt", "AR4997-063", ProductGender.Men, 30.00m, "Dri-FIT",
                "Sweat-wicking performance t-shirt.",
                new[] { ("Dark Grey Heather", 30.00m), ("Black", 30.00m), ("White", 30.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Essential T-Shirt", "DM4688-100", ProductGender.Men, 30.00m, "Standard",
                "Everyday cotton t-shirt with Swoosh.",
                new[] { ("White", 30.00m), ("Black", 30.00m), ("Grey", 30.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Pro Dri-FIT Slim Fit Top", "BV5631-010", ProductGender.Men, 35.00m, "Dri-FIT",
                "Slim-fit compression top for training.",
                new[] { ("Black/White", 35.00m), ("White/Black", 35.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            // Shorts & Pants (5 items)
            clothing.Add(CreateClothingProduct(
                "Nike Pro Shorts", "BV5635-010", ProductGender.Men, 35.00m, "Dri-FIT",
                "Stretchy compression shorts for training.",
                new[] { ("Black/White", 35.00m), ("Navy/White", 35.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Club Fleece Pants", "BV2737-063", ProductGender.Men, 55.00m, "Standard",
                "Comfortable fleece joggers.",
                new[] { ("Grey Heather", 55.00m), ("Black", 55.00m), ("Navy", 55.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Dri-FIT Running Shorts", "CJ5453-010", ProductGender.Men, 30.00m, "Dri-FIT",
                "Lightweight running shorts.",
                new[] { ("Black", 30.00m), ("Navy", 30.00m), ("Red", 30.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Tech Fleece Joggers", "CU4495-010", ProductGender.Men, 110.00m, "Tech Fleece",
                "Premium joggers with innovative fleece.",
                new[] { ("Black/Black", 110.00m), ("Grey/Black", 115.00m) },
                new[] { "S", "M", "L", "XL", "XXL" }
            ));

            return clothing;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateWomensClothing()
        {
            var clothing = new List<Domain.Entities.Product>();

            // Women's Tops (5 items)
            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Essential Fleece Hoodie Women's", "BV4116-063", ProductGender.Women, 55.00m, "Standard",
                "Soft fleece hoodie for women.",
                new[] { ("Grey Heather", 55.00m), ("Black", 55.00m), ("Pink", 60.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Swoosh Sports Bra", "BV3636-010", ProductGender.Women, 30.00m, "Dri-FIT",
                "Medium-support sports bra.",
                new[] { ("Black/White", 30.00m), ("White/Black", 30.00m), ("Pink/White", 35.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Dri-FIT One Women's T-Shirt", "DD0252-010", ProductGender.Women, 30.00m, "Dri-FIT",
                "Soft and stretchy training top.",
                new[] { ("Black", 30.00m), ("White", 30.00m), ("Pink", 30.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Pro 365 Crop Top Women's", "DA0649-010", ProductGender.Women, 35.00m, "Dri-FIT",
                "Slim-fit crop top for training.",
                new[] { ("Black/White", 35.00m), ("Pink/White", 35.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            // Women's Bottoms (5 items)
            clothing.Add(CreateClothingProduct(
                "Nike One Women's Leggings", "DD0252-010", ProductGender.Women, 50.00m, "Dri-FIT",
                "High-waisted training leggings.",
                new[] { ("Black/White", 50.00m), ("Grey/White", 50.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Swoosh Fly Women's Shorts", "DM7196-010", ProductGender.Women, 40.00m, "Dri-FIT",
                "Mid-rise training shorts.",
                new[] { ("Black", 40.00m), ("Pink", 40.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Sportswear Club Fleece Joggers Women's", "BV2747-063", ProductGender.Women, 55.00m, "Standard",
                "Comfortable fleece joggers for women.",
                new[] { ("Grey Heather", 55.00m), ("Black", 55.00m), ("Pink", 60.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            clothing.Add(CreateClothingProduct(
                "Nike Pro 365 Women's Shorts", "CZ9840-010", ProductGender.Women, 35.00m, "Dri-FIT",
                "High-rise compression shorts.",
                new[] { ("Black/White", 35.00m), ("Navy/White", 35.00m) },
                new[] { "XS", "S", "M", "L", "XL" }
            ));

            return clothing;
        }

        private static IEnumerable<Domain.Entities.Product> GenerateAccessories()
        {
            var accessories = new List<Domain.Entities.Product>();

            // Bags (2 items)
            accessories.Add(CreateAccessoryProduct(
                "Nike Brasilia Training Backpack", "BA5954-010", ProductGender.Unisex, 40.00m, "Standard",
                "Spacious and durable training backpack.",
                new[] { ("Black/White", 40.00m), ("Navy/White", 40.00m) }
            ));

            accessories.Add(CreateAccessoryProduct(
                "Nike Brasilia Training Duffel Bag", "BA5957-010", ProductGender.Unisex, 50.00m, "Standard",
                "Large duffel bag for training gear.",
                new[] { ("Black/White", 50.00m), ("Navy/White", 50.00m) }
            ));

            // Hats & Socks (3 items)
            accessories.Add(CreateAccessoryProduct(
                "Nike Sportswear Heritage86 Cap", "AO8611-010", ProductGender.Unisex, 20.00m, "Standard",
                "Classic adjustable cap with Swoosh.",
                new[] { ("Black", 20.00m), ("White", 20.00m), ("Navy", 20.00m) }
            ));

            accessories.Add(CreateAccessoryProduct(
                "Nike Everyday Cushioned Training Socks (3 Pairs)", "SX7664-010", ProductGender.Unisex, 18.00m, "Dri-FIT",
                "Cushioned training socks.",
                new[] { ("Black", 18.00m), ("White", 18.00m), ("Multi", 20.00m) }
            ));

            accessories.Add(CreateAccessoryProduct(
                "Nike Elite Crew Basketball Socks", "SX7627-100", ProductGender.Unisex, 22.00m, "Dri-FIT",
                "Performance basketball socks.",
                new[] { ("White/Black", 22.00m), ("Black/White", 22.00m) }
            ));

            return accessories;
        }

        // Helper methods
        private static Domain.Entities.Product CreateShoeProduct(
            string name, string code, ProductGender gender, decimal basePrice, string technology,
            string description, (string Color, decimal Price)[] colorVariants,
            string imageUrl, string[]? sizes = null)
        {
            sizes ??= gender == ProductGender.Kids
                ? new[] { "3.5Y", "4Y", "5Y", "6Y", "7Y" }
                : gender == ProductGender.Women
                    ? new[] { "6", "7", "8", "9", "10" }
                    : new[] { "8", "9", "10", "11", "12" };

            var productId = Guid.Parse($"20{_productCounter:D6}-0000-0000-0000-000000000000");
            _productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var (color, price) in colorVariants)
            {
                foreach (var size in sizes)
                {
                    var variantId = Guid.Parse($"21{_variantCounter:D6}-0000-0000-0000-000000000000");
                    _variantCounter++;

                    variants.Add(new ProductVariant
                    {
                        Id = variantId,
                        Color = color,
                        Size = size,
                        Sku = $"{code}-{size}-{color.Replace("/", "").Replace(" ", "")}",
                        CurrentPrice = price,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    });
                }
            }

            return new Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = basePrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = ShoesCategoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = imageUrl,
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }

        private static Domain.Entities.Product CreateClothingProduct(
            string name, string code, ProductGender gender, decimal basePrice, string technology,
            string description, (string Color, decimal Price)[] colorVariants, string[] sizes)
        {
            var productId = Guid.Parse($"20{_productCounter:D6}-0000-0000-0000-000000000000");
            _productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var (color, price) in colorVariants)
            {
                foreach (var size in sizes)
                {
                    var variantId = Guid.Parse($"21{_variantCounter:D6}-0000-0000-0000-000000000000");
                    _variantCounter++;

                    variants.Add(new ProductVariant
                    {
                        Id = variantId,
                        Color = color,
                        Size = size,
                        Sku = $"{code}-{size}-{color.Replace("/", "").Replace(" ", "")}",
                        CurrentPrice = price,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    });
                }
            }

            return new Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = basePrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = ClothingCategoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = $"https://static.nike.com/a/images/t_default/placeholder-{productId}.png",
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }

        private static Domain.Entities.Product CreateAccessoryProduct(
            string name, string code, ProductGender gender, decimal basePrice, string technology,
            string description, (string Color, decimal Price)[] colorVariants)
        {
            var productId = Guid.Parse($"20{_productCounter:D6}-0000-0000-0000-000000000000");
            _productCounter++;

            var variants = new List<ProductVariant>();
            foreach (var (color, price) in colorVariants)
            {
                var variantId = Guid.Parse($"21{_variantCounter:D6}-0000-0000-0000-000000000000");
                _variantCounter++;

                variants.Add(new ProductVariant
                {
                    Id = variantId,
                    Color = color,
                    Size = "One Size",
                    Sku = $"{code}-OS-{color.Replace("/", "").Replace(" ", "")}",
                    CurrentPrice = price,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                });
            }

            return new Domain.Entities.Product
            {
                Id = productId,
                Name = name,
                Description = description,
                Code = code,
                Technology = technology,
                Gender = gender,
                BasePrice = basePrice,
                Status = ProductStatus.Active,
                CreatedDate = DateTime.UtcNow,
                CategoryMappings = new List<ProductCategoryMapping>
                {
                    new ProductCategoryMapping { CategoryId = AccessoriesCategoryId }
                },
                Variants = variants,
                Images = new List<ProductImage>
                {
                    new ProductImage
                    {
                        Id = Guid.NewGuid(),
                        Url = $"https://static.nike.com/a/images/t_default/placeholder-{productId}.png",
                        IsMain = true,
                        SortOrder = 0,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
        }
    }
}
