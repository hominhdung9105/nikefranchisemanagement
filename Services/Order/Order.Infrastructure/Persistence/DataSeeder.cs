using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds 12 paid orders:
    /// - 6 for franchisee/store 1
    /// - 6 for franchisee/store 2
    /// </summary>
    public class DataSeeder
    {
        private readonly OrderDbContext _context;

        private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

        private static readonly Guid Franchisee1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");

        private static readonly Guid Franchisee2UserId = Guid.Parse("00000000-0000-0000-0000-000000000007");
        private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid Staff1UserId = Guid.Parse("00000000-0000-0000-0000-000000000004");
        private static readonly Guid Staff2UserId = Guid.Parse("00000000-0000-0000-0000-000000000008");

        private static readonly Guid[] LegacyStoreIds = Enumerable.Range(1, 5)
            .Select(i => Guid.Parse($"30000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price)[] Products =
        {
            (Guid.Parse("21000001-0000-0000-0000-000000000000"), "Nike Air Force 1 '07", "CW2288-111-10-WhiteWhite", "White/White", "10", 110.00m),
            (Guid.Parse("21000011-0000-0000-0000-000000000000"), "Nike Air Max 90", "CN8490-100-9-WhiteGreyBlack", "White/Grey/Black", "9", 130.00m),
            (Guid.Parse("21000021-0000-0000-0000-000000000000"), "Nike Air Max 270", "AH8050-100-9-WhiteBlack", "White/Black", "9", 150.00m),
            (Guid.Parse("21000031-0000-0000-0000-000000000000"), "Nike Pegasus 40", "DV3853-101-10-WhiteBlack", "White/Black", "10", 130.00m),
            (Guid.Parse("21000046-0000-0000-0000-000000000000"), "Nike Dunk Low Retro", "DD1391-100-9-WhiteBlack", "White/Black", "9", 115.00m),
            (Guid.Parse("21000056-0000-0000-0000-000000000000"), "Nike Blazer Mid '77", "BQ6806-100-9-WhiteBlack", "White/Black", "9", 100.00m)
        };

        public DataSeeder(OrderDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await _context.Orders.AnyAsync())
            {
                return;
            }

            var orders = new List<Order.Domain.Entities.Order>();
            for (var monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var month = DateTime.UtcNow.AddMonths(-monthOffset);
                var index = 6 - monthOffset;

                orders.Add(CreateOrder(
                    Guid.Parse($"90000000-0000-0000-0000-{index:D12}"),
                    $"ORD-2026-{index:D4}",
                    Store1Id,
                    Franchisee1Id,
                    GetCreatorForStore1(index),
                    month.AddDays(6),
                    6.0m,
                    GetProductAt(index),
                    GetProductAt(index + 1)));

                orders.Add(CreateOrder(
                    Guid.Parse($"90000000-0000-0000-0000-{(index + 6):D12}"),
                    $"ORD-2026-{(index + 6):D4}",
                    Store2Id,
                    Franchisee2Id,
                    Franchisee2UserId,
                    month.AddDays(8),
                    8.0m,
                    GetProductAt(index + 2),
                    GetProductAt(index + 3)));
            }

            await _context.Orders.AddRangeAsync(orders);
            await _context.SaveChangesAsync();
        }

        private async Task CleanupSeedDataAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => LegacyStoreIds.Contains(o.StoreId) && o.Code.StartsWith("ORD-2026-"))
                .ToListAsync();

            if (orders.Count == 0)
            {
                return;
            }

            _context.Orders.RemoveRange(orders);
            await _context.SaveChangesAsync();
        }

        private static Guid GetCreatorForStore1(int index)
        {
            return GetCycleIndex(index, 3) switch
            {
                0 => ManagerUserId,
                1 => Staff1UserId,
                _ => Staff2UserId
            };
        }

        private static (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price) GetProductAt(int index)
        {
            return Products[GetCycleIndex(index, Products.Length)];
        }

        private static int GetCycleIndex(int value, int length)
        {
            if (length <= 0)
            {
                return 0;
            }

            var normalized = value;
            while (normalized < 0)
            {
                normalized += length;
            }

            while (normalized >= length)
            {
                normalized -= length;
            }

            return normalized;
        }

        private static Order.Domain.Entities.Order CreateOrder(
            Guid orderId,
            string code,
            Guid storeId,
            Guid franchiseeId,
            Guid createdBy,
            DateTime createdAt,
            decimal royaltyRate,
            (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price) primaryProduct,
            (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price) secondaryProduct)
        {
            var items = new List<OrderItem>
            {
                CreateOrderItem(orderId, primaryProduct, 1),
                CreateOrderItem(orderId, secondaryProduct, 2)
            };

            var subTotal = items.Sum(x => x.SubTotal);
            var royaltyFee = Math.Round(subTotal * (royaltyRate / 100m), 2);

            return new Order.Domain.Entities.Order
            {
                Id = orderId,
                Code = code,
                StoreId = storeId,
                FranchiseeId = franchiseeId,
                OrderType = OrderType.InStore,
                Status = OrderStatus.Delivered,
                PaymentMethod = storeId == Store1Id ? PaymentMethod.CreditCard : PaymentMethod.Cash,
                PaymentStatus = PaymentStatus.Paid,
                SubTotal = subTotal,
                DiscountAmount = 0,
                TotalAmount = subTotal,
                RoyaltyRate = royaltyRate,
                RoyaltyFee = royaltyFee,
                NetRevenue = subTotal - royaltyFee,
                CreatedBy = createdBy,
                Note = "Seeded compact demo order",
                CreatedAt = createdAt,
                OrderItems = items
            };
        }

        private static OrderItem CreateOrderItem(
            Guid orderId,
            (Guid VariantId, string ProductName, string SKU, string Color, string Size, decimal Price) product,
            int quantity)
        {
            return new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                ProductVariantId = product.VariantId,
                ProductName = product.ProductName,
                SKU = product.SKU,
                Color = product.Color,
                Size = product.Size,
                UnitPrice = product.Price,
                Quantity = quantity,
                SubTotal = product.Price * quantity
            };
        }
    }
}
