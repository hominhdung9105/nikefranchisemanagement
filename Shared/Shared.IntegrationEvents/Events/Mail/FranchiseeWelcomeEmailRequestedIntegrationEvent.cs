using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class FranchiseeWelcomeEmailRequestedIntegrationEvent : IntegrationEvent
{
    public Guid FranchiseeId { get; init; }
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string TemporaryPassword { get; init; } = string.Empty;
}
