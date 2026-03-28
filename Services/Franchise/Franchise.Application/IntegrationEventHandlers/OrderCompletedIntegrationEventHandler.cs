using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Orders;

namespace Franchise.Application.IntegrationEventHandlers;

public class OrderCompletedIntegrationEventHandler : IIntegrationEventHandler<OrderCompletedIntegrationEvent>
{
    private readonly ILogger<OrderCompletedIntegrationEventHandler> _logger;

    public OrderCompletedIntegrationEventHandler(ILogger<OrderCompletedIntegrationEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(OrderCompletedIntegrationEvent @event)
    {
        _logger.LogInformation(
            "Handled integration event OrderCompletedIntegrationEvent: OrderId={OrderId}, FranchiseeId={FranchiseeId}, Amount={Amount}",
            @event.OrderId,
            @event.FranchiseeId,
            @event.TotalAmount);

        return Task.CompletedTask;
    }
}
