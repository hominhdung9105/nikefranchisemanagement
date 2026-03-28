using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Inventory;

/// <summary>
/// Inventory service publish sau khi tạo Store thành công.
/// IAM service nhận event này để update FranchiseeProfile.StoreId.
/// </summary>
public sealed class StoreCreatedIntegrationEvent : IntegrationEvent
{
    public Guid StoreId { get; init; }
    public Guid FranchiseeId { get; init; }
    public Guid ContractId { get; init; }
}
