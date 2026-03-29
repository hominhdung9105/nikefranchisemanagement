using Franchise.Application.Interface.Repositories;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace Franchise.Application.IntegrationEventHandlers;

public class FranchiseeUserCreatedIntegrationEventHandler : IIntegrationEventHandler<FranchiseeUserCreatedIntegrationEvent>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly ILogger<FranchiseeUserCreatedIntegrationEventHandler> _logger;

    public FranchiseeUserCreatedIntegrationEventHandler(
        IFranchiseeRepository franchiseeRepo,
        ILogger<FranchiseeUserCreatedIntegrationEventHandler> logger)
    {
        _franchiseeRepo = franchiseeRepo;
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
