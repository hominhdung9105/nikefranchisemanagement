using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.IAM;

public sealed class FranchiseeUserCreatedIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public Guid FranchiseeId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string TemporaryPassword { get; init; } = string.Empty;
}
