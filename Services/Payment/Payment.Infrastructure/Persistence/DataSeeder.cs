using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder: 50 Payment records across 5 stores
    /// </summary>
    public class DataSeeder
    {
        private readonly PaymentDbContext _context;

        private static readonly Guid[] StoreIds = new[]
        {
            Guid.Parse("30000000-0000-0000-0000-000000000001"),
            Guid.Parse("30000000-0000-0000-0000-000000000002"),
            Guid.Parse("30000000-0000-0000-0000-000000000003"),
            Guid.Parse("30000000-0000-0000-0000-000000000004"),
            Guid.Parse("30000000-0000-0000-0000-000000000005"),
        };

        private static readonly Guid[] StaffIds = Enumerable.Range(41, 10)
            .Select(i => Guid.Parse($"00000000-0000-0000-0000-{i:D12}")).ToArray();

        public DataSeeder(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await _context.Payments.CountAsync() >= 50) return;

            var payments = new List<Payment.Domain.Entities.Payment>();
            var random = new Random(42);
            var methods = new[] { PaymentMethod.Cash, PaymentMethod.CreditCard, PaymentMethod.BankTransfer };

            for (int i = 0; i < 50; i++)
            {
                var storeId = StoreIds[i % StoreIds.Length];
                var staffId = StaffIds[i % StaffIds.Length];
                var method = methods[i % methods.Length];
                var amount = 110_000m + (i * 15_000m); // VND amounts
                var daysAgo = random.Next(1, 90);
                var paidAt = DateTime.UtcNow.AddDays(-daysAgo);

                payments.Add(new Payment.Domain.Entities.Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = Guid.NewGuid(), // Cross-service ref (no physical FK)
                    OrderCode = $"ORD-2026-{(i + 1):D4}",
                    StoreId = storeId,
                    Method = method,
                    Amount = amount,
                    Status = PaymentStatus.Paid,
                    TransactionCode = $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpper()}",
                    CreatedBy = staffId,
                    PaidAt = paidAt,
                    CreatedAt = paidAt
                });
            }

            await _context.Payments.AddRangeAsync(payments);
            await _context.SaveChangesAsync();
        }
    }
}
