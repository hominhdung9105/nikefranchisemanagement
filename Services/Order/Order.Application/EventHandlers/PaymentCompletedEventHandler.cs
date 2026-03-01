using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Order.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Order.Application.EventHandlers
{
    /// <summary>
    /// CORE FLOW 1 - STEP 8: Handle PaymentCompleted event
    /// Transition: PaymentPending → Paid
    /// Publish: OrderPaid event for Inventory to deduct
    /// </summary>
    public class PaymentCompletedEventHandler : IIntegrationEventHandler<PaymentCompletedIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventBus _eventBus;
        private readonly ILogger<PaymentCompletedEventHandler> _logger;

        public PaymentCompletedEventHandler(
            IUnitOfWork unitOfWork,
            IEventBus eventBus,
            ILogger<PaymentCompletedEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task Handle(PaymentCompletedIntegrationEvent @event)
        {
            _logger.LogInformation("Handling PaymentCompleted for order {OrderNumber} (ID: {OrderId})", 
                @event.OrderNumber, @event.OrderId);

            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(@event.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found", @event.OrderId);
                return;
            }

            // CRITICAL: Verify amount matches (Security check)
            if (order.TotalAmount != @event.Amount)
            {
                _logger.LogError("SECURITY ALERT: Amount mismatch! Order: {OrderAmount}, Payment: {PaymentAmount}", 
                    order.TotalAmount, @event.Amount);
                return;
            }

            // State machine validation: Only allow PaymentPending → Paid
            if (order.Status != OrderStatus.PaymentPending)
            {
                _logger.LogWarning("Cannot transition to Paid. Current status: {Status}. Ignoring duplicate event.", order.Status);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // State transition
                var oldStatus = order.Status;
                order.Status = OrderStatus.Paid;
                order.PaymentStatus = PaymentStatus.Paid;
                order.PaymentTransactionId = @event.TransactionId;
                order.UpdatedAt = DateTime.UtcNow;

                // Add status history
                var statusHistory = new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = oldStatus,
                    ToStatus = OrderStatus.Paid,
                    ChangedAt = DateTime.UtcNow,
                    Note = $"Payment completed. Method: {@event.PaymentMethod}, Transaction: {@event.TransactionId}"
                };
                order.StatusHistories.Add(statusHistory);

                await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Order {OrderId} marked as Paid", @event.OrderId);

                // STEP 8b: Publish OrderPaid event for Inventory to deduct reserved stock
                var orderPaidEvent = new OrderPaidIntegrationEvent
                {
                    OrderId = order.Id,
                    OrderNumber = order.Code,
                    CustomerId = order.CustomerId,
                    StoreId = order.StoreId,
                    TotalAmount = order.TotalAmount,
                    Items = order.OrderItems.Select(item => new OrderPaidIntegrationEvent.OrderItemData
                    {
                        VariantId = item.ProductVariantId,
                        SKU = item.SKU,
                        Quantity = item.Quantity
                    }).ToList()
                };

                await _eventBus.PublishAsync(orderPaidEvent);
                _logger.LogInformation("OrderPaid event published for order {OrderId}", @event.OrderId);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to handle PaymentCompleted for order {OrderId}", @event.OrderId);
            }
        }
    }
}
