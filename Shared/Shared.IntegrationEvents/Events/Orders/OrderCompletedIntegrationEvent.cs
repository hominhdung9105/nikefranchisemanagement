using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Orders;

public sealed class OrderCompletedIntegrationEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public Guid FranchiseeId { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal RoyaltyFee { get; init; }
    public decimal NetRevenue { get; init; }
    public DateTime CompletedAtUtc { get; init; }
}
