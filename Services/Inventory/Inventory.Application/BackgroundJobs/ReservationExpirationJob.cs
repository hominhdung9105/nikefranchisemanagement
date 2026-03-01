using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Inventory.Application.BackgroundJobs
{
    /// <summary>
    /// CORE FLOW 1 - CRITICAL: Release expired stock reservations
    /// Runs every 1 minute to prevent stock leakage
    /// </summary>
    public class ReservationExpirationJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReservationExpirationJob> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);

        public ReservationExpirationJob(
            IServiceProvider serviceProvider,
            ILogger<ReservationExpirationJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🕐 ReservationExpirationJob started. Running every {Interval} minutes.", _interval.TotalMinutes);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredReservationsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "💥 Error processing expired reservations");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("🛑 ReservationExpirationJob stopped.");
        }

        private async Task ProcessExpiredReservationsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            try
            {
                // Find all expired active reservations
                var expiredReservations = await unitOfWork.StockReservations.GetExpiredReservationsAsync();

                if (!expiredReservations.Any())
                {
                    _logger.LogDebug("✅ No expired reservations found.");
                    return;
                }

                _logger.LogInformation("⏰ Found {Count} expired reservations. Releasing stock...", expiredReservations.Count);

                await unitOfWork.BeginTransactionAsync();

                var releasedCount = 0;
                var failedCount = 0;

                foreach (var reservation in expiredReservations)
                {
                    try
                    {
                        _logger.LogDebug("Releasing expired reservation {ReservationId} for order {OrderNumber}, {Quantity}x {SKU}",
                            reservation.Id, reservation.OrderNumber, reservation.Quantity, reservation.SKU);

                        // Get stock record
                        var stock = await unitOfWork.StoreInventories.GetByVariantAndStoreAsync(
                            reservation.ProductVariantId, reservation.StoreId);

                        if (stock == null)
                        {
                            _logger.LogWarning("⚠️ Stock record not found for variant {VariantId} at store {StoreId}",
                                reservation.ProductVariantId, reservation.StoreId);
                            failedCount++;
                            continue;
                        }

                        // Verify reserved quantity
                        if (stock.ReservedQuantity < reservation.Quantity)
                        {
                            _logger.LogError("❌ CRITICAL: Reserved quantity ({Reserved}) < Reservation quantity ({Reservation}) for {SKU}",
                                stock.ReservedQuantity, reservation.Quantity, reservation.SKU);
                            // Continue anyway to prevent further issues
                        }

                        // Release stock: return to available pool
                        stock.Quantity += reservation.Quantity; // Return to total quantity
                        stock.ReservedQuantity -= Math.Min(stock.ReservedQuantity, reservation.Quantity); // Prevent negative
                        stock.UpdatedAt = DateTime.UtcNow;

                        await unitOfWork.StoreInventories.UpdateAsync(stock);

                        // Mark reservation as expired
                        reservation.Status = ReservationStatus.Expired;
                        reservation.CompletedAt = DateTime.UtcNow;
                        await unitOfWork.StockReservations.UpdateAsync(reservation);

                        releasedCount++;

                        _logger.LogInformation("✅ Released {Quantity}x {SKU} from expired reservation for order {OrderNumber}",
                            reservation.Quantity, reservation.SKU, reservation.OrderNumber);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "💥 Failed to release reservation {ReservationId}", reservation.Id);
                        failedCount++;
                    }
                }

                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("🎉 Reservation expiration completed. Released: {Released}, Failed: {Failed}",
                    releasedCount, failedCount);
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "💥 CRITICAL: Failed to process expired reservations");
                throw;
            }
        }
    }
}
