using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds 12 payment records aligned with the compact seeded orders.
    /// </summary>
    public class DataSeeder
    {
        private readonly PaymentDbContext _context;

        private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

        private static readonly Guid Franchisee2UserId = Guid.Parse("00000000-0000-0000-0000-000000000007");
        private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid Staff1UserId = Guid.Parse("00000000-0000-0000-0000-000000000004");
        private static readonly Guid Staff2UserId = Guid.Parse("00000000-0000-0000-0000-000000000008");

        private static readonly Guid[] LegacyStoreIds = Enumerable.Range(1, 5)
            .Select(i => Guid.Parse($"30000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly decimal[] ProductPrices =
        {
            110.00m,
            130.00m,
            150.00m,
            130.00m,
            115.00m,
            100.00m
        };

        public DataSeeder(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await _context.Payments.AnyAsync())
            {
                return;
            }

            var payments = new List<Payment.Domain.Entities.Payment>();

            for (var monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var month = DateTime.UtcNow.AddMonths(-monthOffset);
                var index = 6 - monthOffset;

                payments.Add(CreatePayment(
                    Guid.Parse($"92000000-0000-0000-0000-{index:D12}"),
                    Guid.Parse($"90000000-0000-0000-0000-{index:D12}"),
                    $"ORD-2026-{index:D4}",
                    Store1Id,
                    GetCreatorForStore1(index),
                    CalculateSeedOrderAmount(index, index + 1),
                    month.AddDays(6)));

                payments.Add(CreatePayment(
                    Guid.Parse($"92000000-0000-0000-0000-{(index + 6):D12}"),
                    Guid.Parse($"90000000-0000-0000-0000-{(index + 6):D12}"),
                    $"ORD-2026-{(index + 6):D4}",
                    Store2Id,
                    Franchisee2UserId,
                    CalculateSeedOrderAmount(index + 2, index + 3),
                    month.AddDays(8)));
            }

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();
        }

        private async Task CleanupSeedDataAsync()
        {
            var payments = await _context.Payments
                .Where(p => LegacyStoreIds.Contains(p.StoreId) && p.OrderCode.StartsWith("ORD-2026-"))
                .ToListAsync();

            if (payments.Count == 0)
            {
                return;
            }

            _context.Payments.RemoveRange(payments);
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

        private static Payment.Domain.Entities.Payment CreatePayment(
            Guid paymentId,
            Guid orderId,
            string orderCode,
            Guid storeId,
            Guid createdBy,
            decimal amount,
            DateTime paidAt)
        {
            return new Payment.Domain.Entities.Payment
            {
                Id = paymentId,
                OrderId = orderId,
                OrderCode = orderCode,
                StoreId = storeId,
                Method = storeId == Store1Id ? PaymentMethod.CreditCard : PaymentMethod.Cash,
                Amount = amount,
                Status = PaymentStatus.Paid,
                TransactionCode = $"TXN-{paymentId.ToString("N")[..12].ToUpper()}",
                CreatedBy = createdBy,
                PaidAt = paidAt,
                CreatedAt = paidAt
            };
        }

        private static decimal CalculateSeedOrderAmount(int primaryIndex, int secondaryIndex)
        {
            var primaryPrice = ProductPrices[GetCycleIndex(primaryIndex, ProductPrices.Length)];
            var secondaryPrice = ProductPrices[GetCycleIndex(secondaryIndex, ProductPrices.Length)];
            return primaryPrice + (secondaryPrice * 2);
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
    }
}
