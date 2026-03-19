using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Franchise;

public sealed class FranchiseContractSignedIntegrationEvent : IntegrationEvent
{
    public Guid ContractId { get; init; }
    public Guid FranchiseeId { get; init; }
    public DateTime SignedAtUtc { get; init; }
}
