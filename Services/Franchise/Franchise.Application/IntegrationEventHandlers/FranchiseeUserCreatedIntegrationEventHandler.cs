using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace Franchise.Application.IntegrationEventHandlers;

public class FranchiseeUserCreatedIntegrationEventHandler : IIntegrationEventHandler<FranchiseeUserCreatedIntegrationEvent>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IEmailService _emailService;
    private readonly ILogger<FranchiseeUserCreatedIntegrationEventHandler> _logger;

    public FranchiseeUserCreatedIntegrationEventHandler(
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService,
        ILogger<FranchiseeUserCreatedIntegrationEventHandler> logger)
    {
        _franchiseeRepo = franchiseeRepo;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(FranchiseeUserCreatedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling FranchiseeUserCreatedIntegrationEvent for FranchiseeId: {FranchiseeId}, UserId: {UserId}",
                @event.FranchiseeId, @event.UserId);

            var updated = await _franchiseeRepo.UpdateUserIdAsync(@event.FranchiseeId, @event.UserId);
            if (updated)
            {
                _logger.LogInformation(
                    "Franchisee.UserId updated. FranchiseeId={FranchiseeId}, UserId={UserId}",
                    @event.FranchiseeId, @event.UserId);
            }
            else
            {
                _logger.LogWarning(
                    "Franchisee not found when updating UserId. FranchiseeId={FranchiseeId}",
                    @event.FranchiseeId);
            }

            if (string.IsNullOrWhiteSpace(@event.TemporaryPassword))
            {
                _logger.LogInformation(
                    "Skipping welcome email for FranchiseeId={FranchiseeId} because no temporary password was provided.",
                    @event.FranchiseeId);
                return;
            }

            var subject = "Tai khoan dang nhap he thong Quan ly Nhuong quyen";
            var body = $@"<p>Chuc mung {@event.FullName} da chinh thuc tro thanh Doi tac cua he thong Nike!</p>
                         <p>Tai khoan de ban truy cap vao Portal Franchisee:</p>
                         <ul>
                            <li>Email truy cap: <strong>{@event.Email}</strong></li>
                            <li>Mat khau tam thoi: <strong>{@event.TemporaryPassword}</strong></li>
                         </ul>
                         <p>Vui long dang nhap tren he thong va thao tac doi mat khau ngay lap tuc.</p>";

            await _emailService.SendAsync(@event.Email, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling FranchiseeUserCreatedIntegrationEvent for FranchiseeId: {FranchiseeId}",
                @event.FranchiseeId);
        }
    }
}
