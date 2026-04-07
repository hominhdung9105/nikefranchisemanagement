namespace Payment.Application.Interface.Services;

public interface IPurchaseOrderCompletionClient
{
    Task<bool> NotifyOrderPaidAsync(Guid purchaseOrderId, Guid messageId, CancellationToken cancellationToken = default);
}
