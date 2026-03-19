using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Franchise;

public sealed class FranchiseStoreCreationRequestedIntegrationEvent : IntegrationEvent
{
    public Guid ContractId { get; init; }
    public Guid FranchiseeId { get; init; }
    public string FranchiseeName { get; init; } = string.Empty;
    public string Region { get; init; } = string.Empty;
    public string AddressLine { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public decimal Area { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public DateTime ContractStartDate { get; init; }
    public DateTime ContractEndDate { get; init; }
}
