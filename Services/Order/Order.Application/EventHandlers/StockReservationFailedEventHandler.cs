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
    /// CORE FLOW 1 - STEP 5: Handle StockReservationFailed event
    /// Transition: Pending → Failed
    /// </summary>
    public class StockReservationFailedEventHandler : IIntegrationEventHandler<StockReservationFailedIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StockReservationFailedEventHandler> _logger;

        public StockReservationFailedEventHandler(
            IUnitOfWork unitOfWork,
            ILogger<StockReservationFailedEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(StockReservationFailedIntegrationEvent @event)
        {
            _logger.LogWarning("Stock reservation failed for order {OrderNumber} (ID: {OrderId}). Reason: {Reason}", 
                @event.OrderNumber, @event.OrderId, @event.Reason);

            var order = await _unitOfWork.Orders.GetByIdAsync(@event.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", @event.OrderId);
                return;
            }

            // State machine validation: Only allow Pending → Failed
            if (order.Status != OrderStatus.Pending)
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
                order.UpdatedAt = DateTime.UtcNow;

                // Build detailed note with failed items
                var failedItemsNote = @event.FailedItems.Count > 0 
                    ? $"\nFailed items: {string.Join(", ", @event.FailedItems)}" 
                    : "";

                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = oldStatus,
                    ToStatus = OrderStatus.Failed,
                    ChangedAt = DateTime.UtcNow,
                    Note = $"Stock reservation failed: {@event.Reason}{failedItemsNote}"
                };
                order.StatusHistories.Add(statusHistory);

                await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Order {OrderId} marked as Failed", @event.OrderId);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to handle StockReservationFailed for order {OrderId}", @event.OrderId);
            }
        }
    }
}
