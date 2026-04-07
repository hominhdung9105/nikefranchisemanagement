using System.Net.Http.Json;
using PurchaseOrder.Application.Common.Interfaces.Services;

namespace PurchaseOrder.Infrastructure.Services;

public class PaymentIntegrationService : IPaymentIntegrationService
{
    private readonly HttpClient _httpClient;

    public PaymentIntegrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> InitVnPayPaymentAsync(Guid purchaseOrderId, string orderCode, Guid storeId, decimal amount, string returnUrl, string? clientIp, Guid staffId)
    {
        var request = new
        {
            OrderId = purchaseOrderId,
            TargetType = "PurchaseOrder",
            OrderCode = orderCode,
            StoreId = storeId,
            Amount = amount,
            ReturnUrl = returnUrl,
            ClientIp = clientIp,
            CreatedBy = staffId
        };

        var response = await _httpClient.PostAsJsonAsync("/api/payments/internal/vnpay/init", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PaymentUrlResponse>>();
        if (result == null || !result.Succeeded || result.Data == null)
            throw new Exception("Failed to initialize VNPay payment.");

        return result.Data.PaymentUrl;
    }

    private class ApiResponse<T>
    {
        public bool Succeeded { get; set; }
        public T? Data { get; set; }
    }

    private class PaymentUrlResponse
    {
        public string PaymentUrl { get; set; } = string.Empty;
    }
}
