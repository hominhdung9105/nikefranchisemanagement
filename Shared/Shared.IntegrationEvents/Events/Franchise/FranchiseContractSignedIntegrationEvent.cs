using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Franchise;

public sealed class FranchiseContractSignedIntegrationEvent : IntegrationEvent
{
    public Guid ContractId { get; init; }
    public Guid FranchiseeId { get; init; }
    public string FranchiseeName { get; init; } = string.Empty;
    public string FranchiseeEmail { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string NationalId { get; init; } = string.Empty;
    public DateTime SignedAtUtc { get; init; }
}
