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
                _logger.LogWarning(
                    "Skipping welcome email for FranchiseeId={FranchiseeId}, Email={Email} because no temporary password was provided. This usually means the IAM user already existed and the event was replayed or reused.",
                    @event.FranchiseeId,
                    @event.Email);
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

            _logger.LogInformation(
                "Attempting to send franchisee welcome email for FranchiseeId={FranchiseeId}, UserId={UserId}, Email={Email}",
                @event.FranchiseeId,
                @event.UserId,
                @event.Email);

            await _emailService.SendAsync(@event.Email, subject, body);

            _logger.LogInformation(
                "Franchisee welcome email sent for FranchiseeId={FranchiseeId}, UserId={UserId}, Email={Email}",
                @event.FranchiseeId,
                @event.UserId,
                @event.Email);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling FranchiseeUserCreatedIntegrationEvent for FranchiseeId: {FranchiseeId}",
                @event.FranchiseeId);
            throw;
        }
    }
}
