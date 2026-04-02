using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class ConsultantAssignedEmailRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string ApplicationCode { get; init; } = string.Empty;
}
