namespace Order.Application.Interface.Services;

public interface IPaymentIntegrationService
{
    Task<bool> CreateCashPaymentAsync(Guid orderId, string orderCode, Guid storeId, decimal amount, Guid createdBy);
    Task<InitVnPayPaymentResult?> InitVnPayAsync(InitVnPayPaymentRequest request);
}

public class InitVnPayPaymentRequest
{
    public Guid OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public decimal Amount { get; set; }
    public Guid CreatedBy { get; set; }
    public string ReturnUrl { get; set; } = string.Empty;
    public string? ClientIp { get; set; }
}

public class InitVnPayPaymentResult
{
    public Guid PaymentId { get; set; }
    public string PaymentUrl { get; set; } = string.Empty;
    public string TransactionCode { get; set; } = string.Empty;
}
