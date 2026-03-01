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
    /// CORE FLOW 1 - STEP 9: Deduct Reserved Stock when OrderPaid
    /// Confirms the reservation and moves stock from Reserved to Sold
    /// </summary>
    public class OrderPaidEventHandler : IIntegrationEventHandler<OrderPaidIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderPaidEventHandler> _logger;

        public OrderPaidEventHandler(
            IUnitOfWork unitOfWork,
            ILogger<OrderPaidEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(OrderPaidIntegrationEvent @event)
        {
            _logger.LogInformation("💰 [STEP 9] Deducting stock for paid order {OrderNumber} (ID: {OrderId})",
                @event.OrderNumber, @event.OrderId);

            // CRITICAL: Idempotency check
            if (await _unitOfWork.ProcessedEvents.IsEventProcessedAsync(@event.EventId))
            {
                _logger.LogWarning("⚠️ Event {EventId} already processed. Skipping.", @event.EventId);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var item in @event.Items)
                {
                    _logger.LogDebug("Deducting {Quantity}x {SKU} from reserved stock",
                        item.Quantity, item.SKU);

                    // STEP 9a: Find the reservation
                    var reservation = await _unitOfWork.StockReservations.GetByOrderAndVariantAsync(
                        @event.OrderId, item.VariantId);

                    if (reservation == null)
                    {
                        _logger.LogWarning("⚠️ Reservation not found for order {OrderId}, variant {VariantId}. Skipping.",
                            @event.OrderId, item.VariantId);
                        continue;
                    }

                    // STEP 9b: Verify reservation status
                    if (reservation.Status != ReservationStatus.Active)
                    {
                        _logger.LogWarning("⚠️ Reservation {ReservationId} is not active (Status: {Status}). Skipping.",
                            reservation.Id, reservation.Status);
                        continue;
                    }

                    // STEP 9c: Verify quantity matches
                    if (reservation.Quantity != item.Quantity)
                    {
                        _logger.LogWarning("⚠️ Quantity mismatch! Reserved: {Reserved}, Order: {Order}",
                            reservation.Quantity, item.Quantity);
                        // Continue anyway but log for reconciliation
                    }

                    // STEP 9d: Get stock record
                    var stock = await _unitOfWork.StoreInventories.GetByVariantAndStoreAsync(
                        item.VariantId, @event.StoreId);

                    if (stock == null)
                    {
                        _logger.LogError("❌ Stock record not found for variant {VariantId} at store {StoreId}",
                            item.VariantId, @event.StoreId);
                        continue;
                    }

                    // STEP 9e: Check reserved quantity is sufficient
                    if (stock.ReservedQuantity < item.Quantity)
                    {
                        _logger.LogError("❌ CRITICAL: Reserved quantity ({Reserved}) < Order quantity ({Order}) for {SKU}",
                            stock.ReservedQuantity, item.Quantity, item.SKU);
                        // This should never happen if Step 4 worked correctly
                        // Continue but flag for reconciliation
                    }

                    // STEP 9f: Deduct from reserved
                    var beforeReserved = stock.ReservedQuantity;
                    stock.ReservedQuantity -= item.Quantity;
                    stock.UpdatedAt = DateTime.UtcNow;

                    // Optional: Track sold quantity
                    // stock.SoldQuantity += item.Quantity; // If you have this field

                    await _unitOfWork.StoreInventories.UpdateAsync(stock);

                    // STEP 9g: Mark reservation as completed
                    reservation.Status = ReservationStatus.Completed;
                    reservation.CompletedAt = DateTime.UtcNow;
                    await _unitOfWork.StockReservations.UpdateAsync(reservation);

                    _logger.LogInformation("✅ Deducted {Quantity}x {SKU}. Reserved: {Before} → {After}",
                        item.Quantity, item.SKU, beforeReserved, stock.ReservedQuantity);
                }

                // Mark event as processed
                await _unitOfWork.ProcessedEvents.MarkEventAsProcessedAsync(
                    @event.EventId,
                    nameof(OrderPaidIntegrationEvent),
                    $"OrderId: {@event.OrderId}, Items: {@event.Items.Count}");

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("✅ [STEP 9] Stock deducted successfully for order {OrderNumber}",
                    @event.OrderNumber);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "💥 [STEP 9] CRITICAL ERROR: Failed to deduct stock for order {OrderNumber}",
                    @event.OrderNumber);

                // TODO: Alert system - this needs manual intervention
                // Consider publishing a StockDeductionFailed event for monitoring
            }
        }
    }
}
