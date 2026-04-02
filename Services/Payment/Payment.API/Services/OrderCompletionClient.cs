using Payment.Application.Interface.Services;

namespace Payment.API.Services;

public class OrderCompletionClient : IOrderCompletionClient
{
    private readonly HttpClient _http;

    public OrderCompletionClient(HttpClient http) => _http = http;

    public async Task<bool> NotifyOrderPaidAsync(Guid orderId)
    {
        var response = await _http.PostAsync($"/api/internal/orders/{orderId}/complete-payment", null);
        return response.IsSuccessStatusCode;
    }
}
