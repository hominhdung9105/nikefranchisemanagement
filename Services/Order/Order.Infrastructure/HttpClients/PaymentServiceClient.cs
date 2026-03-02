using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Order.Application.Interface.Services;

namespace Order.Infrastructure.HttpClients
{
    /// <summary>
    /// HTTP Client to call Payment Service internal APIs
    /// </summary>
    public class PaymentServiceClient : IPaymentServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentServiceClient> _logger;

        public PaymentServiceClient(HttpClient httpClient, ILogger<PaymentServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> CreatePaymentRecordAsync(Guid orderId, string orderNumber, decimal amount, string paymentMethod)
        {
            _logger.LogInformation("📤 Calling Payment Service to create payment record for order {OrderNumber}", orderNumber);

            try
            {
                var request = new
                {
                    OrderId = orderId,
                    OrderNumber = orderNumber,
                    Amount = amount,
                    PaymentMethod = paymentMethod
                };

                var response = await _httpClient.PostAsJsonAsync("/api/payments/internal/create-record", request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✅ Payment record created successfully for order {OrderNumber}", orderNumber);
                    return true;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("⚠️ Failed to create payment record for order {OrderNumber}. Status: {StatusCode}, Error: {Error}",
                    orderNumber, response.StatusCode, errorContent);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Exception calling Payment Service for order {OrderNumber}", orderNumber);
                return false;
            }
        }
    }
}
