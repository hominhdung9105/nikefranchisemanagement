using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Orders;

public sealed class PurchaseOrderApprovedIntegrationEvent : IntegrationEvent
{
    public Guid PurchaseOrderId { get; init; }
    public Guid FranchiseeId { get; init; }
    public DateTime ApprovedAtUtc { get; init; }
}
