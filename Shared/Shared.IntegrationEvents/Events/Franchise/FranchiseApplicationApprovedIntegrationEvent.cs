using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Franchise;

public sealed class FranchiseApplicationApprovedIntegrationEvent : IntegrationEvent
{
    public Guid ApplicationId { get; init; }
    public string ApplicationCode { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PreferredRegion { get; init; } = string.Empty;
}
