using IAM.Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Inventory;

namespace IAM.Application.IntegrationEventHandlers;

/// <summary>
/// Nhận StoreCreatedIntegrationEvent từ Inventory service và cập nhật FranchiseeProfile.StoreId.
/// </summary>
public class StoreCreatedIntegrationEventHandler : IIntegrationEventHandler<StoreCreatedIntegrationEvent>
{
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly ILogger<StoreCreatedIntegrationEventHandler> _logger;

    public StoreCreatedIntegrationEventHandler(
        IProfileServiceClient profileServiceClient,
        ILogger<StoreCreatedIntegrationEventHandler> logger)
    {
        _profileServiceClient = profileServiceClient;
        _logger = logger;
    }

    public async Task Handle(StoreCreatedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling StoreCreatedIntegrationEvent: StoreId={StoreId}, FranchiseeId={FranchiseeId}",
                @event.StoreId, @event.FranchiseeId);

            var updated = await _profileServiceClient.LinkFranchiseeStoreAsync(
                @event.FranchiseeId,
                @event.StoreId);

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
