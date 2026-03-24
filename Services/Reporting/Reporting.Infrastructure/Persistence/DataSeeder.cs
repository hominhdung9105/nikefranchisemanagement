using Microsoft.EntityFrameworkCore;
using Reporting.Domain.Entities;

namespace Reporting.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder: 60 MonthlyRoyaltyReports (10 franchisees × 6 months) + 50 AuditLogs
    /// </summary>
    public class DataSeeder
    {
        private readonly ReportingDbContext _context;

        // Cross-service fixed GUIDs matching Franchise.DataSeeder
        private static readonly Guid[] FranchiseeIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"40000000-0000-0000-0000-{i:D12}")).ToArray();

        private static readonly Guid AdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public DataSeeder(ReportingDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedMonthlyRoyaltyReportsAsync();
            await SeedAuditLogsAsync();
        }

        private async Task SeedMonthlyRoyaltyReportsAsync()
        {
            if (await _context.MonthlyRoyaltyReports.CountAsync() >= 60) return;

            var reports = new List<MonthlyRoyaltyReport>();

            for (int monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var period = DateTime.UtcNow.AddMonths(-monthOffset).ToString("yyyy-MM");

                for (int i = 0; i < 10; i++)
                {
                    var totalOrders = 40 + (i * 5) + (monthOffset * 2);
                    var avgOrderValue = 150_000m + (i * 10_000m);
                    var grossRevenue = totalOrders * avgOrderValue;
                    var royaltyRate = 0.08m;
                    var royaltyFee = Math.Round(grossRevenue * royaltyRate, 0);

                    reports.Add(new MonthlyRoyaltyReport
                    {
                        Id = Guid.NewGuid(),
                        FranchiseeId = FranchiseeIds[i],
                        Period = period,
                        TotalOrders = totalOrders,
                        GrossRevenue = grossRevenue,
                        TotalRoyaltyFee = royaltyFee,
                        NetRevenue = grossRevenue - royaltyFee,
                        GeneratedAt = DateTime.UtcNow.AddMonths(-monthOffset).AddDays(5)
                    });
                }
            }

            await _context.MonthlyRoyaltyReports.AddRangeAsync(reports);
            await _context.SaveChangesAsync();
        }

        private async Task SeedAuditLogsAsync()
        {
            if (await _context.AuditLogs.CountAsync() >= 50) return;

            var actions = new[]
            {
                "LOGIN", "LOGOUT", "CREATE_APPLICATION", "APPROVE_APPLICATION", "REJECT_APPLICATION",
                "ASSIGN_CONSULTANT", "CREATE_SITE_INSPECTION", "APPROVE_SITE_INSPECTION", "SELECT_PACKAGE",
                "CREATE_CONTRACT", "SIGN_CONTRACT", "CREATE_STORE", "UPDATE_STORE_STATUS",
                "CREATE_PURCHASE_ORDER", "APPROVE_PURCHASE_ORDER", "SHIP_PURCHASE_ORDER", "DELIVER_PURCHASE_ORDER",
                "CREATE_ORDER", "PROCESS_PAYMENT"
            };

            var entities = new[]
            {
                "User", "FranchiseApplication", "FranchiseContract", "Store", "PurchaseOrder", "Order", "Payment"
            };

            var auditLogs = new List<AuditLog>();
            var random = new Random(42);

            for (int i = 0; i < 50; i++)
            {
                var action = actions[i % actions.Length];
                var entity = entities[i % entities.Length];
                var daysAgo = random.Next(1, 60);

                auditLogs.Add(new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = AdminId,
                    ServiceName = "FranchiseService",
                    Action = action,
                    EntityType = entity,
                    EntityId = Guid.NewGuid(),
                    OldData = null,
                    NewData = $"{{ \"action\": \"{action}\", \"entity\": \"{entity}\", \"index\": {i + 1} }}",
                    IpAddress = $"192.168.1.{(i % 254) + 1}",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)",
                    CreatedAt = DateTime.UtcNow.AddDays(-daysAgo).AddHours(-random.Next(0, 23))
                });
            }

            await _context.AuditLogs.AddRangeAsync(auditLogs);
            await _context.SaveChangesAsync();
        }
    }
}
