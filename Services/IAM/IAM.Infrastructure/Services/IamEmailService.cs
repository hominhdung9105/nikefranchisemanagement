using IAM.Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Mail;

namespace IAM.Infrastructure.Services;

public class IamEmailService : IIamEmailService
{
    private readonly IEventBus _eventBus;
    private readonly ILogger<IamEmailService> _logger;

    public IamEmailService(IEventBus eventBus, ILogger<IamEmailService> logger)
    {
        _eventBus = eventBus;
        _logger = logger;
    }

    public Task PublishStaffWelcomeEmailAsync(string toEmail, string fullName, string username, string temporaryPassword, string role)
    {
        _logger.LogInformation("Publishing staff welcome email event for {Email}, Role={Role}", toEmail, role);
        return _eventBus.PublishAsync(new StaffWelcomeEmailRequestedIntegrationEvent
        {
            RecipientEmail = toEmail,
            RecipientName = fullName,
            Username = username,
            TemporaryPassword = temporaryPassword,
            Role = role
        });
    }

    public Task PublishFranchiseeWelcomeEmailAsync(Guid franchiseeId, string toEmail, string fullName, string temporaryPassword)
    {
        _logger.LogInformation("Publishing franchisee welcome email event for {Email}, FranchiseeId={FranchiseeId}", toEmail, franchiseeId);
        return _eventBus.PublishAsync(new FranchiseeWelcomeEmailRequestedIntegrationEvent
        {
            FranchiseeId = franchiseeId,
            RecipientEmail = toEmail,
            RecipientName = fullName,
            TemporaryPassword = temporaryPassword
        });
    }
}
