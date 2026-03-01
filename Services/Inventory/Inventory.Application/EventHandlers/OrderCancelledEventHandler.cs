using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Inventory.Application.EventHandlers
{
    /// <summary>
    /// CANCEL FLOW: Release Reserved Stock when Order Cancelled
    /// Returns reserved stock back to available pool
    /// </summary>
    public class OrderCancelledEventHandler : IIntegrationEventHandler<OrderCancelledIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderCancelledEventHandler> _logger;

        public OrderCancelledEventHandler(
            IUnitOfWork unitOfWork,
            ILogger<OrderCancelledEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(OrderCancelledIntegrationEvent @event)
        {
            _logger.LogInformation("❌ [CANCEL FLOW] Releasing stock for cancelled order {OrderNumber} (ID: {OrderId}). Reason: {Reason}",
                @event.OrderNumber, @event.OrderId, @event.Reason);

            // CRITICAL: Idempotency check
            if (await _unitOfWork.ProcessedEvents.IsEventProcessedAsync(@event.EventId))
            {
                _logger.LogWarning("⚠️ Event {EventId} already processed. Skipping.", @event.EventId);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // Get all reservations for this order
                var reservations = await _unitOfWork.StockReservations.GetByOrderIdWithDetailsAsync(@event.OrderId);

                if (!reservations.Any())
                {
                    _logger.LogWarning("⚠️ No reservations found for order {OrderId}. Order may have been cancelled before stock reservation.",
                        @event.OrderId);
                    
                    // Mark event as processed anyway
                    await _unitOfWork.ProcessedEvents.MarkEventAsProcessedAsync(
                        @event.EventId,
                        nameof(OrderCancelledIntegrationEvent),
                        $"OrderId: {@event.OrderId}, No reservations found");

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();
                    return;
                }

                foreach (var reservation in reservations)
                {
                    // Only release active reservations
                    if (reservation.Status != ReservationStatus.Active)
                    {
                        _logger.LogDebug("Skipping reservation {ReservationId} with status {Status}",
                            reservation.Id, reservation.Status);
                        continue;
                    }

                    _logger.LogDebug("Releasing {Quantity}x {SKU} from reserved stock",
                        reservation.Quantity, reservation.SKU);

                    // Get stock record
                    var stock = await _unitOfWork.StoreInventories.GetByVariantAndStoreAsync(
                        reservation.ProductVariantId, reservation.StoreId);

                    if (stock == null)
                    {
                        _logger.LogError("❌ Stock record not found for variant {VariantId} at store {StoreId}",
                            reservation.ProductVariantId, reservation.StoreId);
                        continue;
                    }

                    // Verify reserved quantity
                    if (stock.ReservedQuantity < reservation.Quantity)
                    {
                        _logger.LogError("❌ CRITICAL: Reserved quantity ({Reserved}) < Reservation quantity ({Reservation}) for {SKU}",
                            stock.ReservedQuantity, reservation.Quantity, reservation.SKU);
                        // This indicates data inconsistency - needs reconciliation
                        // Continue anyway to prevent further issues
                    }

                    // Release stock: move from reserved back to available
                    var beforeReserved = stock.ReservedQuantity;
                    var beforeQuantity = stock.Quantity;

                    stock.Quantity += reservation.Quantity; // Return to total quantity
                    stock.ReservedQuantity -= reservation.Quantity; // Decrease reserved
                    stock.UpdatedAt = DateTime.UtcNow;

                    await _unitOfWork.StoreInventories.UpdateAsync(stock);

                    // Mark reservation as released
                    reservation.Status = ReservationStatus.Released;
                    reservation.CompletedAt = DateTime.UtcNow;
                    await _unitOfWork.StockReservations.UpdateAsync(reservation);

                    _logger.LogInformation("✅ Released {Quantity}x {SKU}. Available: {BeforeAvail} → {AfterAvail}, Reserved: {BeforeRes} → {AfterRes}",
                        reservation.Quantity, reservation.SKU,
                        beforeQuantity - beforeReserved, stock.AvailableQuantity,
                        beforeReserved, stock.ReservedQuantity);
                }

                // Mark event as processed
                await _unitOfWork.ProcessedEvents.MarkEventAsProcessedAsync(
                    @event.EventId,
                    nameof(OrderCancelledIntegrationEvent),
                    $"OrderId: {@event.OrderId}, Released {reservations.Count(r => r.Status == ReservationStatus.Active)} items");

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("✅ [CANCEL FLOW] Stock released successfully for order {OrderNumber}",
                    @event.OrderNumber);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "💥 [CANCEL FLOW] CRITICAL ERROR: Failed to release stock for order {OrderNumber}",
                    @event.OrderNumber);

                // TODO: Alert system - stock is stuck in reserved state
                // Needs manual intervention or reconciliation job
            }
        }
    }
}
