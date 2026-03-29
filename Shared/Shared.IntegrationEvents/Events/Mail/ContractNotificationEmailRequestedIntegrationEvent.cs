using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.Mail;

public sealed class ContractNotificationEmailRequestedIntegrationEvent : IntegrationEvent
{
    public string RecipientEmail { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string ContractCode { get; init; } = string.Empty;
    public decimal RoyaltyRate { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string Region { get; init; } = string.Empty;
    public string ContractSigningLink { get; init; } = string.Empty;
}
