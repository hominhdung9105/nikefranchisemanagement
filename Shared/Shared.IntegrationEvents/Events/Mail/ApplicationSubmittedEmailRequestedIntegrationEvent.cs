using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class ApplicationSubmittedEmailRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string ApplicationCode { get; init; } = string.Empty;
    public string ApplicationStatus { get; init; } = string.Empty;
}
