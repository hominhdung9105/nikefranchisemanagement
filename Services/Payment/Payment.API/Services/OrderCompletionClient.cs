using Payment.Application.Interface.Services;

namespace Payment.API.Services;

public class OrderCompletionClient : IOrderCompletionClient
{
    private readonly HttpClient _http;

    public OrderCompletionClient(HttpClient http) => _http = http;

    public async Task<bool> NotifyOrderPaidAsync(Guid orderId, Guid messageId, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/internal/orders/{orderId}/complete-payment");
        request.Headers.Add("X-Message-Id", messageId.ToString());

        var response = await _http.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
