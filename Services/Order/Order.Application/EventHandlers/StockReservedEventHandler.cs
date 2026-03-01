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
    /// CORE FLOW 1 - STEP 5: Handle StockReserved event
    /// Transition: Pending → PaymentPending
    /// </summary>
    public class StockReservedEventHandler : IIntegrationEventHandler<StockReservedIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StockReservedEventHandler> _logger;

        public StockReservedEventHandler(
            IUnitOfWork unitOfWork,
            ILogger<StockReservedEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(StockReservedIntegrationEvent @event)
        {
            _logger.LogInformation("Handling StockReserved for order {OrderNumber} (ID: {OrderId})", 
                @event.OrderNumber, @event.OrderId);

            var order = await _unitOfWork.Orders.GetByIdAsync(@event.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", @event.OrderId);
                return;
            }

            // State machine validation: Only allow Pending → PaymentPending
            if (order.Status != OrderStatus.Pending)
            {
                _logger.LogWarning("Cannot transition to PaymentPending. Current status: {Status}", order.Status);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // State transition
                var oldStatus = order.Status;
                order.Status = OrderStatus.PaymentPending;
                order.UpdatedAt = DateTime.UtcNow;

                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = oldStatus,
                    ToStatus = OrderStatus.PaymentPending,
                    ChangedAt = DateTime.UtcNow,
                    Note = $"Stock reserved successfully. Expires at: {@event.ReservationExpireAt:yyyy-MM-dd HH:mm:ss}"
                };
                order.StatusHistories.Add(statusHistory);

                await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Order {OrderId} transitioned to PaymentPending", @event.OrderId);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to handle StockReserved for order {OrderId}", @event.OrderId);
            }
        }
    }
}
