namespace Payment.Application.Interface.Services;

public interface IOrderCompletionClient
{
    Task<bool> NotifyOrderPaidAsync(Guid orderId);
}
