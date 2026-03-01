using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Order.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Order.Application.EventHandlers
{
    /// <summary>
    /// Handle PaymentFailed event
    /// Transition: PaymentPending → Failed
    /// </summary>
    public class PaymentFailedEventHandler : IIntegrationEventHandler<PaymentFailedIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventBus _eventBus;
        private readonly ILogger<PaymentFailedEventHandler> _logger;

        public PaymentFailedEventHandler(
            IUnitOfWork unitOfWork,
            IEventBus eventBus,
            ILogger<PaymentFailedEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task Handle(PaymentFailedIntegrationEvent @event)
        {
            _logger.LogWarning("Payment failed for order {OrderNumber} (ID: {OrderId}). Reason: {Reason}", 
                @event.OrderNumber, @event.OrderId, @event.Reason);

            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(@event.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", @event.OrderId);
                return;
            }

            // State machine validation: Only allow PaymentPending → Failed
            if (order.Status != OrderStatus.PaymentPending)
            {
                _logger.LogWarning("Cannot transition to Failed. Current status: {Status}", order.Status);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // State transition
                var oldStatus = order.Status;
                order.Status = OrderStatus.Failed;
                order.PaymentStatus = PaymentStatus.Failed;
                order.UpdatedAt = DateTime.UtcNow;

                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = oldStatus,
                    ToStatus = OrderStatus.Failed,
                    ChangedAt = DateTime.UtcNow,
                    Note = $"Payment failed: {@event.Reason}"
                };
                order.StatusHistories.Add(statusHistory);

                await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Order {OrderId} marked as Failed due to payment failure", @event.OrderId);

                // Publish OrderCancelled to release stock
                var cancelledEvent = new OrderCancelledIntegrationEvent
                {
                    OrderId = order.Id,
                    OrderNumber = order.Code,
                    StoreId = order.StoreId,
                    Reason = $"Payment failed: {@event.Reason}"
                };

                await _eventBus.PublishAsync(cancelledEvent);
                _logger.LogInformation("OrderCancelled event published for failed payment");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to handle PaymentFailed for order {OrderId}", @event.OrderId);
            }
        }
    }
}
