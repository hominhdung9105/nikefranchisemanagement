using IAM.Application.Common.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Inventory;

namespace IAM.Application.IntegrationEventHandlers;

/// <summary>
/// Nhận StoreCreatedIntegrationEvent từ Inventory service và cập nhật FranchiseeProfile.StoreId.
/// </summary>
public class StoreCreatedIntegrationEventHandler : IIntegrationEventHandler<StoreCreatedIntegrationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StoreCreatedIntegrationEventHandler> _logger;

    public StoreCreatedIntegrationEventHandler(
        IUnitOfWork unitOfWork,
        ILogger<StoreCreatedIntegrationEventHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(StoreCreatedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling StoreCreatedIntegrationEvent: StoreId={StoreId}, FranchiseeId={FranchiseeId}",
                @event.StoreId, @event.FranchiseeId);

            var updated = await _unitOfWork.FranchiseeProfiles
                .UpdateStoreIdAsync(@event.FranchiseeId, @event.StoreId);

            if (updated)
            {
                _logger.LogInformation(
                    "FranchiseeProfile.StoreId updated. FranchiseeId={FranchiseeId}, StoreId={StoreId}",
                    @event.FranchiseeId, @event.StoreId);
            }
            else
            {
                _logger.LogWarning(
                    "FranchiseeProfile not found when updating StoreId. FranchiseeId={FranchiseeId}",
                    @event.FranchiseeId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling StoreCreatedIntegrationEvent for FranchiseeId={FranchiseeId}",
                @event.FranchiseeId);
        }
    }
}
