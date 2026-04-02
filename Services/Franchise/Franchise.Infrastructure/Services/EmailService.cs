using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Mail;

namespace Franchise.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly IContractAccessTokenService _contractAccessTokenService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailSettings> options,
        IContractAccessTokenService contractAccessTokenService,
        IEventBus eventBus,
        ILogger<EmailService> logger)
    {
        _settings = options.Value;
        _contractAccessTokenService = contractAccessTokenService;
        _eventBus = eventBus;
        _logger = logger;
    }

    public Task PublishApplicationSubmittedAsync(string toEmail, string franchiseeName, string applicationCode, string applicationStatus)
        => PublishAsync(new ApplicationSubmittedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode,
            ApplicationStatus = applicationStatus
        });

    public Task PublishApplicationApprovedAsync(string toEmail, string franchiseeName, string applicationCode)
        => PublishAsync(new ApplicationApprovedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode
        });

    public Task PublishApplicationRejectedAsync(string toEmail, string franchiseeName, string applicationCode, string rejectReason)
        => PublishAsync(new ApplicationRejectedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode,
            RejectReason = rejectReason
        });

    public Task PublishConsultantAssignedAsync(string toEmail, string franchiseeName, string applicationCode)
        => PublishAsync(new ConsultantAssignedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode
        });

    public Task PublishSiteInspectionApprovedAsync(string toEmail, string franchiseeName, string applicationCode)
        => PublishAsync(new SiteInspectionApprovedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode
        });

    public Task PublishSiteInspectionRejectedAsync(string toEmail, string franchiseeName, string applicationCode, string reviewNote)
        => PublishAsync(new SiteInspectionRejectedEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ApplicationCode = applicationCode,
            ReviewNote = reviewNote
        });

    public Task PublishContractSentAsync(string toEmail, string franchiseeName, string contractCode)
        => PublishAsync(new ContractSentEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ContractCode = contractCode
        });

    public Task PublishContractSigningOtpAsync(string toEmail, string franchiseeName, string contractCode, string otpCode, int expiresInMinutes)
        => PublishAsync(new ContractSigningOtpRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ContractCode = contractCode,
            OtpCode = otpCode,
            ExpiresInMinutes = expiresInMinutes
        });

    public Task PublishContractNotificationAsync(
        string toEmail,
        string franchiseeName,
        string contractCode,
        decimal royaltyRate,
        DateTime startDate,
        DateTime endDate,
        string region,
        Guid contractId,
        Guid signingTokenId,
        DateTime signingTokenExpiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(_settings.FrontendUrl))
            throw new InvalidOperationException("FrontendUrl is not configured in EmailSettings.");

        var token = Uri.EscapeDataString(_contractAccessTokenService.GenerateContractAccessToken(
            contractId,
            signingTokenId,
            signingTokenExpiresAtUtc));
        var contractSigningLink = $"{_settings.FrontendUrl.TrimEnd('/')}{_settings.ContractSigningPath}?contractId={contractId}&token={token}";

        return PublishAsync(new ContractNotificationEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = franchiseeName,
            ContractCode = contractCode,
            RoyaltyRate = royaltyRate,
            StartDate = startDate,
            EndDate = endDate,
            Region = region,
            ContractSigningLink = contractSigningLink
        });
    }

    private Task PublishAsync<TEvent>(TEvent @event) where TEvent : IntegrationEvent
    {
        _logger.LogInformation("Publishing mail event {EventName} for recipient {Recipient}", typeof(TEvent).Name, ResolveRecipient(@event));
        return _eventBus.PublishAsync(@event);
    }

    private static string ResolveRecipient<TEvent>(TEvent @event) where TEvent : IntegrationEvent
        => @event switch
        {
            ApplicationSubmittedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ApplicationApprovedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ApplicationRejectedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ConsultantAssignedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            SiteInspectionApprovedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            SiteInspectionRejectedEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ContractNotificationEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ContractSentEmailRequestedIntegrationEvent e => e.RecipientEmail,
            ContractSigningOtpRequestedIntegrationEvent e => e.RecipientEmail,
            _ => string.Empty
        };
}
