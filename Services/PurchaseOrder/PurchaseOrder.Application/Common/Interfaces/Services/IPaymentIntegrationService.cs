namespace PurchaseOrder.Application.Common.Interfaces.Services;

public interface IPaymentIntegrationService
{
    Task<string> InitVnPayPaymentAsync(Guid purchaseOrderId, string orderCode, Guid storeId, decimal amount, string returnUrl, string? clientIp, Guid staffId);
}
