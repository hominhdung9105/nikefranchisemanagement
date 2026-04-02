using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class ContractSigningOtpRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string ContractCode { get; init; } = string.Empty;
    public string OtpCode { get; init; } = string.Empty;
    public int ExpiresInMinutes { get; init; }
}
