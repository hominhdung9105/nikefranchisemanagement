using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Orders;

public sealed class PurchaseOrderDeliveredIntegrationEvent : IntegrationEvent
{
    public Guid PurchaseOrderId { get; init; }
    public Guid FranchiseeId { get; init; }
    public DateTime DeliveredAtUtc { get; init; }
}
