using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Application.EventHandlers
{
    /// <summary>
    /// CORE FLOW 1 - STEP 4: Reserve Stock when OrderPlaced
    /// This is the MOST CRITICAL handler - prevents oversell
    /// </summary>
    public class OrderPlacedEventHandler : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventBus _eventBus;
        private readonly ILogger<OrderPlacedEventHandler> _logger;

        public OrderPlacedEventHandler(
            IUnitOfWork unitOfWork,
            IEventBus eventBus,
            ILogger<OrderPlacedEventHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task Handle(OrderPlacedIntegrationEvent @event)
        {
            _logger.LogInformation("📦 [STEP 4] Handling OrderPlaced for order {OrderNumber} (ID: {OrderId})",
                @event.OrderNumber, @event.OrderId);

            // CRITICAL: Idempotency check (prevent duplicate processing)
            if (await _unitOfWork.ProcessedEvents.IsEventProcessedAsync(@event.EventId))
            {
                _logger.LogWarning("⚠️ Event {EventId} already processed. Skipping.", @event.EventId);
                return;
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var failedItems = new List<string>();
                var reservations = new List<StockReservation>();

                // STEP 4a: Reserve all items in SINGLE transaction (all-or-nothing)
                foreach (var item in @event.Items)
                {
                    _logger.LogDebug("Reserving {Quantity}x {SKU} at store {StoreId}",
                        item.Quantity, item.SKU, @event.StoreId);

                    // Get current stock
                    var stock = await _unitOfWork.StoreInventories.GetByVariantAndStoreAsync(
                        item.VariantId, @event.StoreId);

                    if (stock == null)
                    {
                        var errorMsg = $"{item.SKU}: Stock record not found";
                        failedItems.Add(errorMsg);
                        _logger.LogWarning("❌ {Error}", errorMsg);
                        continue;
                    }

                    // CRITICAL: Check available quantity
                    if (stock.AvailableQuantity < item.Quantity)
                    {
                        var errorMsg = $"{item.SKU}: Need {item.Quantity}, Available {stock.AvailableQuantity}";
                        failedItems.Add(errorMsg);
                        _logger.LogWarning("❌ Insufficient stock: {Error}", errorMsg);
                        continue;
                    }

                    // STEP 4b: Reserve stock (with optimistic concurrency via RowVersion)
                    try
                    {
                        // Decrease available, increase reserved
                        stock.Quantity -= item.Quantity; // Total quantity unchanged but moved to reserved
                        stock.ReservedQuantity += item.Quantity;
                        stock.UpdatedAt = DateTime.UtcNow;

                        await _unitOfWork.StoreInventories.UpdateAsync(stock);

                        // STEP 4c: Create reservation record
                        var reservation = new StockReservation
                        {
                            Id = Guid.NewGuid(),
                            OrderId = @event.OrderId,
                            OrderNumber = @event.OrderNumber,
                            ProductVariantId = item.VariantId,
                            SKU = item.SKU,
                            StoreId = @event.StoreId,
                            Quantity = item.Quantity,
                            ReservedAt = DateTime.UtcNow,
                            ExpiresAt = DateTime.UtcNow.AddMinutes(15), // 15 minute expiration
                            Status = ReservationStatus.Active
                        };

                        await _unitOfWork.StockReservations.AddAsync(reservation);
                        reservations.Add(reservation);

                        _logger.LogDebug("✅ Reserved {Quantity}x {SKU}. Available: {Before} → {After}",
                            item.Quantity, item.SKU,
                            stock.AvailableQuantity + item.Quantity, stock.AvailableQuantity);
                    }
                    catch (Exception ex)
                    {
                        // Optimistic concurrency exception or other DB error
                        var errorMsg = $"{item.SKU}: Failed to reserve ({ex.Message})";
                        failedItems.Add(errorMsg);
                        _logger.LogError(ex, "❌ Failed to reserve {SKU}", item.SKU);
                    }
                }

                // STEP 4d: All-or-nothing check
                if (failedItems.Any())
                {
                    // Rollback entire transaction
                    await _unitOfWork.RollbackTransactionAsync();

                    _logger.LogWarning("❌ [STEP 4] Stock reservation FAILED for order {OrderNumber}. Rolling back all items.",
                        @event.OrderNumber);

                    // Publish StockReservationFailed event
                    var failedEvent = new StockReservationFailedIntegrationEvent
                    {
                        OrderId = @event.OrderId,
                        OrderNumber = @event.OrderNumber,
                        Reason = "Insufficient stock or concurrency conflict",
                        FailedItems = failedItems
                    };

                    await _eventBus.PublishAsync(failedEvent);
                    _logger.LogInformation("📤 Published StockReservationFailed event for order {OrderNumber}",
                        @event.OrderNumber);

                    return;
                }

                // STEP 4e: Mark event as processed (idempotency)
                await _unitOfWork.ProcessedEvents.MarkEventAsProcessedAsync(
                    @event.EventId,
                    nameof(OrderPlacedIntegrationEvent),
                    $"OrderId: {@event.OrderId}, Items: {@event.Items.Count}");

                // Commit transaction
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("✅ [STEP 4] Stock reserved successfully for order {OrderNumber}. Reserved {Count} items.",
                    @event.OrderNumber, reservations.Count);

                // STEP 4f: Publish StockReserved event
                var successEvent = new StockReservedIntegrationEvent
                {
                    OrderId = @event.OrderId,
                    OrderNumber = @event.OrderNumber,
                    ReservationExpireAt = DateTime.UtcNow.AddMinutes(15)
                };

                await _eventBus.PublishAsync(successEvent);
                _logger.LogInformation("📤 [STEP 4] Published StockReserved event for order {OrderNumber}. Expires at: {ExpiresAt}",
                    @event.OrderNumber, successEvent.ReservationExpireAt);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "💥 [STEP 4] CRITICAL ERROR: Failed to reserve stock for order {OrderNumber}",
                    @event.OrderNumber);

                // Publish failure event
                var failedEvent = new StockReservationFailedIntegrationEvent
                {
                    OrderId = @event.OrderId,
                    OrderNumber = @event.OrderNumber,
                    Reason = $"System error: {ex.Message}",
                    FailedItems = new List<string> { "System error during reservation" }
                };

                await _eventBus.PublishAsync(failedEvent);
            }
        }
    }
}
