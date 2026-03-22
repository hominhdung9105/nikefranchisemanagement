using Inventory.Application.Features.Admin.Commands.CreateStore;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.Inventory;

namespace Inventory.Application.IntegrationEventHandlers;

public class FranchiseStoreCreationRequestedIntegrationEventHandler
    : IIntegrationEventHandler<FranchiseStoreCreationRequestedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly IEventBus _eventBus;
    private readonly ILogger<FranchiseStoreCreationRequestedIntegrationEventHandler> _logger;

    // Dùng Guid.Empty làm system actor khi store được tạo tự động qua event
    private static readonly Guid SystemActorId = Guid.Empty;

    public FranchiseStoreCreationRequestedIntegrationEventHandler(
        IMediator mediator,
        IEventBus eventBus,
        ILogger<FranchiseStoreCreationRequestedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _eventBus = eventBus;
        _logger   = logger;
    }

    public async Task Handle(FranchiseStoreCreationRequestedIntegrationEvent @event)
    {
        _logger.LogInformation(
            "Handling FranchiseStoreCreationRequestedIntegrationEvent: ContractId={ContractId}, FranchiseeId={FranchiseeId}",
            @event.ContractId, @event.FranchiseeId);

        try
        {
            var request = new CreateStoreRequest
            {
                FranchiseeId = @event.FranchiseeId,
                ContractId   = @event.ContractId,
                Name         = $"Nike Store - {@event.FranchiseeName}",
                Region       = @event.Region,
                AddressLine  = @event.AddressLine,
                City         = @event.City,
                Area         = @event.Area,
                Phone        = @event.Phone,
                Email        = @event.Email
            };

            var result = await _mediator.Send(new CreateStoreCommand(SystemActorId, request));

            if (result.Succeeded && result.Data != null)
            {
                _logger.LogInformation(
                    "Store created successfully. StoreId={StoreId} for ContractId={ContractId}",
                    result.Data.Id, @event.ContractId);

                await _eventBus.PublishAsync(new StoreCreatedIntegrationEvent
                {
                    StoreId      = result.Data.Id,
                    FranchiseeId = @event.FranchiseeId,
                    ContractId   = @event.ContractId
                });
            }
            else
            {
                _logger.LogWarning(
                    "Store creation returned failure for ContractId={ContractId}: {Message}",
                    @event.ContractId, result.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling FranchiseStoreCreationRequestedIntegrationEvent for ContractId={ContractId}",
                @event.ContractId);
        }
    }
}
