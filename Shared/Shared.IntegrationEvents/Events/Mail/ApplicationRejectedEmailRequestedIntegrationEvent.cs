using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class ApplicationRejectedEmailRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string ApplicationCode { get; init; } = string.Empty;
    public string RejectReason { get; init; } = string.Empty;
}
