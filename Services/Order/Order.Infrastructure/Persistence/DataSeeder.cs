using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder: 50 Orders with 2–3 items each = ~120 OrderItems across 5 stores
    /// </summary>
    public class DataSeeder
    {
        private readonly OrderDbContext _context;

        // Cross-service fixed GUIDs matching Inventory.DataSeeder
        private static readonly Guid[] StoreIds = new[]
        {
            Guid.Parse("30000000-0000-0000-0000-000000000001"),
            Guid.Parse("30000000-0000-0000-0000-000000000002"),
            Guid.Parse("30000000-0000-0000-0000-000000000003"),
            Guid.Parse("30000000-0000-0000-0000-000000000004"),
            Guid.Parse("30000000-0000-0000-0000-000000000005"),
        };

        // Cross-service fixed GUIDs matching Franchise.DataSeeder
        private static readonly Guid[] FranchiseeIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"40000000-0000-0000-0000-{i:D12}")).ToArray();

        // Staff user IDs (IAM seeder IDs 41-50)
        private static readonly Guid[] StaffIds = Enumerable.Range(41, 10)
            .Select(i => Guid.Parse($"00000000-0000-0000-0000-{i:D12}")).ToArray();

        // Sample product variant IDs (matching Product.DataSeeder pattern 21xxxxxx)
        private static readonly (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price)[] Products = new[]
        {
            (Guid.Parse("21000001-0000-0000-0000-000000000000"), "Nike Air Force 1 '07", "CW2288-111-10-WhiteWhite", "White/White", "10", 110.00m),
            (Guid.Parse("21000002-0000-0000-0000-000000000000"), "Nike Air Force 1 '07", "CW2288-111-9-WhiteWhite",  "White/White", "9",  110.00m),
            (Guid.Parse("21000006-0000-0000-0000-000000000000"), "Nike Air Force 1 Low",  "CW2288-001-10-BlackWhite", "Black/White", "10", 110.00m),
            (Guid.Parse("21000011-0000-0000-0000-000000000000"), "Nike Air Max 90",        "CN8490-100-9-WhiteGreyBlack", "White/Grey/Black", "9",  130.00m),
            (Guid.Parse("21000012-0000-0000-0000-000000000000"), "Nike Air Max 90",        "CN8490-100-10-WhiteGreyBlack", "White/Grey/Black", "10", 130.00m),
            (Guid.Parse("21000021-0000-0000-0000-000000000000"), "Nike Air Max 270",       "AH8050-100-9-WhiteBlack",  "White/Black", "9",  150.00m),
            (Guid.Parse("21000031-0000-0000-0000-000000000000"), "Nike Pegasus 40",        "DV3853-101-10-WhiteBlack", "White/Black", "10", 130.00m),
            (Guid.Parse("21000046-0000-0000-0000-000000000000"), "Nike Dunk Low Retro",    "DD1391-100-9-WhiteBlack",  "White/Black", "9",  115.00m),
            (Guid.Parse("21000051-0000-0000-0000-000000000000"), "Nike Dunk High Retro",   "DD1399-105-10-WhiteBlack", "White/Black", "10", 125.00m),
            (Guid.Parse("21000056-0000-0000-0000-000000000000"), "Nike Blazer Mid '77",    "BQ6806-100-9-WhiteBlack",  "White/Black", "9",  100.00m),
        };

        public DataSeeder(OrderDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await _context.Orders.CountAsync() >= 50) return;

            var orders = new List<Order.Domain.Entities.Order>();
            var random = new Random(42);
            var paymentMethods = new[] { PaymentMethod.Cash, PaymentMethod.CreditCard, PaymentMethod.BankTransfer };

            for (int i = 0; i < 50; i++)
            {
                var storeId = StoreIds[i % StoreIds.Length];
                var franchiseeIdx = i % FranchiseeIds.Length;
                var staffId = StaffIds[i % StaffIds.Length];
                var paymentMethod = paymentMethods[i % paymentMethods.Length];
                var daysAgo = random.Next(1, 90);

                // Pick 2-3 items per order
                int itemCount = 2 + (i % 2);
                var orderItems = new List<OrderItem>();
                decimal subTotal = 0;

                for (int j = 0; j < itemCount; j++)
                {
                    var product = Products[(i + j) % Products.Length];
                    var qty = 1 + (j % 2);
                    var itemSubTotal = product.Price * qty;
                    subTotal += itemSubTotal;

                    orderItems.Add(new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductVariantId = product.VariantId,
                        ProductName = product.ProductName,
                        SKU = product.SKU,
                        Color = product.Color,
                        Size = product.Size,
                        UnitPrice = product.Price,
                        Quantity = qty,
                        SubTotal = itemSubTotal
                    });
                }

                var royaltyRate = 0.08m;
                var royaltyFee = Math.Round(subTotal * royaltyRate, 2);
                var orderId = Guid.NewGuid();

                foreach (var item in orderItems)
                    item.OrderId = orderId;

                orders.Add(new Order.Domain.Entities.Order
                {
                    Id = orderId,
                    Code = $"ORD-2026-{(i + 1):D4}",
                    StoreId = storeId,
                    FranchiseeId = FranchiseeIds[franchiseeIdx],
                    OrderType = OrderType.InStore,
                    Status = OrderStatus.Delivered,
                    PaymentMethod = paymentMethod,
                    PaymentStatus = PaymentStatus.Paid,
                    SubTotal = subTotal,
                    DiscountAmount = 0,
                    TotalAmount = subTotal,
                    RoyaltyRate = 8.0m,
                    RoyaltyFee = royaltyFee,
                    NetRevenue = subTotal - royaltyFee,
                    CreatedBy = staffId,
                    CreatedAt = DateTime.UtcNow.AddDays(-daysAgo),
                    OrderItems = orderItems
                });
            }

            await _context.Orders.AddRangeAsync(orders);
            await _context.SaveChangesAsync();
        }
    }
}
