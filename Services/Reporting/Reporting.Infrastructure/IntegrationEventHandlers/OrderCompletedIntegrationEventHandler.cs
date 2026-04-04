using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Reporting.Domain.Entities;
using Reporting.Infrastructure.Persistence;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Orders;

namespace Reporting.Infrastructure.IntegrationEventHandlers;

public class OrderCompletedIntegrationEventHandler
    : IIntegrationEventHandler<OrderCompletedIntegrationEvent>
{
    private readonly ReportingDbContext _context;
    private readonly ILogger<OrderCompletedIntegrationEventHandler> _logger;

    public OrderCompletedIntegrationEventHandler(
        ReportingDbContext context,
        ILogger<OrderCompletedIntegrationEventHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Handle(OrderCompletedIntegrationEvent @event)
    {
        if (@event.OrderId == Guid.Empty || @event.FranchiseeId == Guid.Empty)
        {
            _logger.LogWarning(
                "Skip monthly report aggregation because event payload is invalid. OrderId={OrderId}, FranchiseeId={FranchiseeId}",
                @event.OrderId,
                @event.FranchiseeId);
            return;
        }

        var completedAtUtc = @event.CompletedAtUtc == default
            ? DateTime.UtcNow
            : DateTime.SpecifyKind(@event.CompletedAtUtc, DateTimeKind.Utc);
        var period = completedAtUtc.ToString("yyyy-MM");

        var report = await _context.MonthlyRoyaltyReports
            .FirstOrDefaultAsync(x => x.FranchiseeId == @event.FranchiseeId && x.Period == period);

        if (report == null)
        {
            report = new MonthlyRoyaltyReport
            {
                Id = Guid.NewGuid(),
                FranchiseeId = @event.FranchiseeId,
                Period = period,
                TotalOrders = 0,
                GrossRevenue = 0m,
                TotalRoyaltyFee = 0m,
                NetRevenue = 0m,
                GeneratedAt = completedAtUtc
            };
            await _context.MonthlyRoyaltyReports.AddAsync(report);
        }

        report.TotalOrders += 1;
        report.GrossRevenue += @event.TotalAmount;
        report.TotalRoyaltyFee += @event.RoyaltyFee;
        report.NetRevenue += @event.NetRevenue;
        report.GeneratedAt = completedAtUtc;

        await _context.AuditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            ServiceName = "OrderService",
            Action = "UPDATE_MONTHLY_ROYALTY_REPORT",
            EntityType = nameof(MonthlyRoyaltyReport),
            EntityId = report.Id,
            NewData = $"{{ \"orderId\": \"{@event.OrderId}\", \"period\": \"{period}\", \"amount\": {@event.TotalAmount}, \"royaltyFee\": {@event.RoyaltyFee}, \"netRevenue\": {@event.NetRevenue} }}",
            CreatedAt = completedAtUtc
        });

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Monthly royalty report updated from order event. FranchiseeId={FranchiseeId}, Period={Period}, OrderId={OrderId}",
            @event.FranchiseeId,
            period,
            @event.OrderId);
    }
}
