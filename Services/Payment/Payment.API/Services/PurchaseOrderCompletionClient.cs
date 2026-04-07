using Payment.Application.Interface.Services;

namespace Payment.API.Services;

public class PurchaseOrderCompletionClient : IPurchaseOrderCompletionClient
{
    private readonly HttpClient _http;

    public PurchaseOrderCompletionClient(HttpClient http) => _http = http;

    public async Task<bool> NotifyOrderPaidAsync(Guid purchaseOrderId, Guid messageId, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/internal/purchase-orders/{purchaseOrderId}/complete-payment");
        request.Headers.Add("X-Message-Id", messageId.ToString());

        var response = await _http.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
