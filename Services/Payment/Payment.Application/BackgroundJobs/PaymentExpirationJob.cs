using Payment.Application.Interface.Repositories;
using Payment.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;

namespace Payment.Application.BackgroundJobs
{
    /// <summary>
    /// TIMEOUT FLOW: Cancel expired payments after 15 minutes
    /// Publishes PaymentFailed event to trigger order cancellation
    /// </summary>
    public class PaymentExpirationJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PaymentExpirationJob> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);

        public PaymentExpirationJob(
            IServiceProvider serviceProvider,
            ILogger<PaymentExpirationJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🕐 PaymentExpirationJob started. Running every {Interval} minutes.", _interval.TotalMinutes);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredPaymentsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "💥 Error processing expired payments");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("🛑 PaymentExpirationJob stopped.");
        }

        private async Task ProcessExpiredPaymentsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

            try
            {
                var now = DateTime.UtcNow;

                // Find all pending payments that expired
                var expiredPayments = (await unitOfWork.Payments.GetAllAsync())
                    .Where(p => p.Status == PaymentTransactionStatus.Pending
                                && p.ExpiresAt.HasValue
                                && p.ExpiresAt.Value <= now)
                    .ToList();

                if (!expiredPayments.Any())
                {
                    _logger.LogDebug("✅ No expired payments found.");
                    return;
                }

                _logger.LogInformation("⏰ Found {Count} expired payments. Marking as failed...", expiredPayments.Count);

                await unitOfWork.BeginTransactionAsync();

                var failedCount = 0;

                foreach (var payment in expiredPayments)
                {
                    try
                    {
                        _logger.LogDebug("Expiring payment {PaymentId} for order {OrderNumber}",
                            payment.Id, payment.OrderNumber);

                        // Mark payment as failed
                        payment.Status = PaymentTransactionStatus.Failed;
                        await unitOfWork.Payments.UpdateAsync(payment);

                        // Publish PaymentFailed event to trigger order cancellation
                        var evt = new PaymentFailedIntegrationEvent
                        {
                            PaymentId = payment.Id,
                            OrderId = payment.OrderId,
                            OrderNumber = payment.OrderNumber,
                            Reason = "Payment expired after 15 minutes"
                        };

                        await eventBus.PublishAsync(evt);

                        failedCount++;

                        _logger.LogInformation("✅ Expired payment {PaymentId} for order {OrderNumber}. PaymentFailed event published.",
                            payment.Id, payment.OrderNumber);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "💥 Failed to expire payment {PaymentId}", payment.Id);
                    }
                }

                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("🎉 Payment expiration completed. Expired: {Count}", failedCount);
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "💥 CRITICAL: Failed to process expired payments");
                throw;
            }
        }
    }
}
