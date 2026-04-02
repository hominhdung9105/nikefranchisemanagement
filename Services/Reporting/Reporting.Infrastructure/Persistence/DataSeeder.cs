using Microsoft.EntityFrameworkCore;
using Reporting.Domain.Entities;

namespace Reporting.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds a lightweight reporting dataset matching the compact franchise seed.
    /// </summary>
    public class DataSeeder
    {
        private readonly ReportingDbContext _context;

        private static readonly Guid Franchisee1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");
        private static readonly Guid[] LegacyFranchiseeIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"40000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid AdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public DataSeeder(ReportingDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await HasExistingDataAsync())
            {
                return;
            }

            await SeedMonthlyRoyaltyReportsAsync();
            await SeedAuditLogsAsync();
        }

        private async Task<bool> HasExistingDataAsync()
        {
            return await _context.MonthlyRoyaltyReports.AnyAsync()
                || await _context.AuditLogs.AnyAsync();
        }

        private async Task CleanupSeedDataAsync()
        {
            var reports = await _context.MonthlyRoyaltyReports
                .Where(x => LegacyFranchiseeIds.Contains(x.FranchiseeId))
                .ToListAsync();
            var auditLogs = await _context.AuditLogs
                .Where(x => x.UserId == AdminUserId && x.ServiceName == "FranchiseService")
                .ToListAsync();

            _context.MonthlyRoyaltyReports.RemoveRange(reports);
            _context.AuditLogs.RemoveRange(auditLogs);

            await _context.SaveChangesAsync();
        }

        private async Task SeedMonthlyRoyaltyReportsAsync()
        {
            var reports = new List<MonthlyRoyaltyReport>();

            for (var monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var month = DateTime.UtcNow.AddMonths(-monthOffset);
                var period = month.ToString("yyyy-MM");
                var growthStep = 5 - monthOffset;

                reports.Add(CreateReport(
                    Franchisee1Id,
                    period,
                    totalOrders: 24 + growthStep * 2,
                    grossRevenue: 180_000_000m + growthStep * 12_000_000m,
                    royaltyRate: 0.06m,
                    generatedAt: month.AddDays(6)));

                reports.Add(CreateReport(
                    Franchisee2Id,
                    period,
                    totalOrders: 16 + growthStep * 2,
                    grossRevenue: 120_000_000m + growthStep * 9_000_000m,
                    royaltyRate: 0.08m,
                    generatedAt: month.AddDays(6)));
            }

            await _context.MonthlyRoyaltyReports.AddRangeAsync(reports);
            await _context.SaveChangesAsync();
        }

        private async Task SeedAuditLogsAsync()
        {
            var now = DateTime.UtcNow;

            var logs = new[]
            {
                CreateAuditLog("CREATE_CONTRACT", "FranchiseContract", ContractEntityId(1), now.AddMonths(-6).AddDays(-14)),
                CreateAuditLog("CREATE_STORE", "Store", StoreEntityId(1), now.AddMonths(-6).AddDays(-10)),
                CreateAuditLog("CREATE_ORDER", "Order", OrderEntityId(1), now.AddMonths(-5).AddDays(-20)),
                CreateAuditLog("PROCESS_PAYMENT", "Payment", PaymentEntityId(1), now.AddMonths(-5).AddDays(-20)),
                CreateAuditLog("APPROVE_APPLICATION", "FranchiseApplication", ApplicationEntityId(2), now.AddMonths(-5).AddDays(-25)),
                CreateAuditLog("CREATE_CONTRACT", "FranchiseContract", ContractEntityId(2), now.AddMonths(-5).AddDays(-14)),
                CreateAuditLog("CREATE_STORE", "Store", StoreEntityId(2), now.AddMonths(-5).AddDays(-11)),
                CreateAuditLog("ASSIGN_CONSULTANT", "FranchiseApplication", ApplicationEntityId(3), now.AddDays(-10)),
                CreateAuditLog("CREATE_SITE_INSPECTION", "SiteInspection", Guid.Parse("52000000-0000-0000-0000-000000000003"), now.AddDays(-5)),
                CreateAuditLog("GENERATE_REPORT", "MonthlyRoyaltyReport", Guid.NewGuid(), now.AddDays(-1))
            };

            await _context.AuditLogs.AddRangeAsync(logs);
            await _context.SaveChangesAsync();
        }

        private static MonthlyRoyaltyReport CreateReport(
            Guid franchiseeId,
            string period,
            int totalOrders,
            decimal grossRevenue,
            decimal royaltyRate,
            DateTime generatedAt)
        {
            var royaltyFee = Math.Round(grossRevenue * royaltyRate, 2);

            return new MonthlyRoyaltyReport
            {
                Id = Guid.NewGuid(),
                FranchiseeId = franchiseeId,
                Period = period,
                TotalOrders = totalOrders,
                GrossRevenue = grossRevenue,
                TotalRoyaltyFee = royaltyFee,
                NetRevenue = grossRevenue - royaltyFee,
                GeneratedAt = generatedAt
            };
        }

        private static AuditLog CreateAuditLog(string action, string entityType, Guid entityId, DateTime createdAt)
        {
            return new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = AdminUserId,
                ServiceName = "FranchiseService",
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                NewData = $"{{ \"action\": \"{action}\", \"entityType\": \"{entityType}\" }}",
                IpAddress = "127.0.0.1",
                UserAgent = "SeedData/1.0",
                CreatedAt = createdAt
            };
        }

        private static Guid ApplicationEntityId(int index)
            => Guid.Parse($"50000000-0000-0000-0000-{index:D12}");

        private static Guid ContractEntityId(int index)
            => Guid.Parse($"60000000-0000-0000-0000-{index:D12}");

        private static Guid StoreEntityId(int index)
            => Guid.Parse($"30000000-0000-0000-0000-{index:D12}");

        private static Guid OrderEntityId(int index)
            => Guid.Parse($"90000000-0000-0000-0000-{index:D12}");

        private static Guid PaymentEntityId(int index)
            => Guid.Parse($"92000000-0000-0000-0000-{index:D12}");
    }
}
