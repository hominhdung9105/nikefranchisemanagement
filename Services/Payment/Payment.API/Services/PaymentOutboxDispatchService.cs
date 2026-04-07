using System.Text.Json;
using Payment.Application.Interface.Repositories;
using Payment.Application.Interface.Services;

namespace Payment.API.Services;

public sealed class PaymentOutboxDispatchService(
    IServiceScopeFactory scopeFactory,
    ILogger<PaymentOutboxDispatchService> logger)
{
    public async Task DispatchPendingMessagesAsync(int batchSize = 20, CancellationToken cancellationToken = default)
    {
        using var scope = scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var orderCompletionClient = scope.ServiceProvider.GetRequiredService<IOrderCompletionClient>();
        var poCompletionClient = scope.ServiceProvider.GetRequiredService<IPurchaseOrderCompletionClient>();
        var pendingMessages = await unitOfWork.OutboxMessages.GetPendingAsync(batchSize, cancellationToken);

        foreach (var message in pendingMessages)
        {
            message.AttemptCount++;
            message.LastAttemptAt = DateTime.UtcNow;

            try
            {
                switch (message.Type)
                {
                    case Payment.Domain.Entities.PaymentOutboxMessage.OrderPaidType:
                    {
                        var payload = JsonSerializer.Deserialize<OrderPaidOutboxPayload>(message.Payload);
                        if (payload == null)
                            throw new InvalidOperationException("Order paid outbox payload is invalid.");

                        bool dispatched;
                        if (payload.TargetType == "PurchaseOrder")
                        {
                            dispatched = await poCompletionClient.NotifyOrderPaidAsync(
                                payload.OrderId,
                                message.Id,
                                cancellationToken);
                        }
                        else
                        {
                            dispatched = await orderCompletionClient.NotifyOrderPaidAsync(
                                payload.OrderId,
                                message.Id,
                                cancellationToken);
                        }

                        if (!dispatched)
                            throw new InvalidOperationException("Order completion endpoint returned a non-success status.");

                        message.ProcessedAt = DateTime.UtcNow;
                        message.Error = null;
                        break;
                    }
                    default:
                        throw new InvalidOperationException($"Unsupported outbox message type '{message.Type}'.");
                }
            }
            catch (Exception ex)
            {
                message.Error = ex.Message;
                logger.LogWarning(ex,
                    "Failed to dispatch payment outbox message {MessageId} of type {MessageType}.",
                    message.Id,
                    message.Type);
            }

            await unitOfWork.OutboxMessages.UpdateAsync(message);
            await unitOfWork.SaveChangesAsync();
        }
    }

    private sealed class OrderPaidOutboxPayload
    {
        public Guid OrderId { get; init; }
        public string TargetType { get; init; } = "Order";
    }
}
