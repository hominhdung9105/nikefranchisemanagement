using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class StaffWelcomeEmailRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string TemporaryPassword { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
}
