using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class EmailVerificationOtpRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string OtpCode { get; init; } = string.Empty;
    public int ExpiresInMinutes { get; init; }
}

public sealed class PasswordResetOtpRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string OtpCode { get; init; } = string.Empty;
    public int ExpiresInMinutes { get; init; }
}
