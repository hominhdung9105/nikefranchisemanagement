using Microsoft.Extensions.Hosting;

namespace Payment.API.Services;

public sealed class PaymentOutboxDispatcherHostedService(
    PaymentOutboxDispatchService dispatchService,
    ILogger<PaymentOutboxDispatcherHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed while dispatching payment outbox messages.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task DispatchPendingMessagesAsync(CancellationToken cancellationToken)
        => await dispatchService.DispatchPendingMessagesAsync(20, cancellationToken);
}
