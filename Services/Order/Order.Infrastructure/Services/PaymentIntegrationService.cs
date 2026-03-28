using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Order.Application.Interface.Services;
using Shared.Common;

namespace Order.Infrastructure.Services;

public class PaymentIntegrationService : IPaymentIntegrationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PaymentIntegrationService> _logger;

    public PaymentIntegrationService(HttpClient httpClient, ILogger<PaymentIntegrationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> CreateCashPaymentAsync(Guid orderId, string orderCode, Guid storeId, decimal amount, Guid createdBy)
    {
        try
        {
            var payload = new
            {
                OrderId = orderId,
                OrderCode = orderCode,
                StoreId = storeId,
                Amount = amount,
                CreatedBy = createdBy
            };
            var response = await _httpClient.PostAsJsonAsync("/api/payments/internal/cash", payload);
            if (!response.IsSuccessStatusCode)
                return false;
            var wrapped = await response.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            return wrapped?.Succeeded == true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateCashPayment failed for order {OrderId}", orderId);
            return false;
        }
    }

    public async Task<InitVnPayPaymentResult?> InitVnPayAsync(InitVnPayPaymentRequest request)
    {
        try
        {
            var payload = new
            {
                request.OrderId,
                request.OrderCode,
                request.StoreId,
                request.Amount,
                request.CreatedBy,
                request.ReturnUrl,
                request.ClientIp
            };
            var response = await _httpClient.PostAsJsonAsync("/api/payments/internal/vnpay/init", payload);
            if (!response.IsSuccessStatusCode)
                return null;
            var wrapped = await response.Content.ReadFromJsonAsync<ApiResponse<VnPayInitPayload>>();
            if (wrapped?.Succeeded != true || wrapped.Data == null)
                return null;
            return new InitVnPayPaymentResult
            {
                PaymentId = wrapped.Data.PaymentId,
                PaymentUrl = wrapped.Data.PaymentUrl,
                TransactionCode = wrapped.Data.TransactionCode
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "InitVnPay failed for order {OrderId}", request.OrderId);
            return null;
        }
    }

    private sealed class VnPayInitPayload
    {
        public Guid PaymentId { get; set; }
        public string PaymentUrl { get; set; } = string.Empty;
        public string TransactionCode { get; set; } = string.Empty;
    }
}
