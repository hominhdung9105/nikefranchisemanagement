using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Reporting.Application.DTOs;
using Reporting.Application.Interface.Services;

namespace Reporting.Infrastructure.Services
{
    public class ReportingIntegrationService : IReportingIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ReportingIntegrationService> _logger;

        public ReportingIntegrationService(HttpClient httpClient, ILogger<ReportingIntegrationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Tuple<decimal, decimal, decimal, int, List<RecentOrderDto>>> GetStoreOrderMetricsAsync(Guid storeId)
        {
            try
            {
                // This assumes Order Service exposes an endpoint to get metrics for a store
                var response = await _httpClient.GetAsync($"/api/orders/metrics/{storeId}");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<OrderMetricsResponse>();
                    if (data != null)
                        return Tuple.Create(data.RevenueToday, data.RevenueThisWeek, data.RevenueThisMonth, data.TotalOrdersToday, data.RecentOrders);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get order metrics from Order Service.");
            }

            return Tuple.Create(0m, 0m, 0m, 0, new List<RecentOrderDto>());
        }

        public async Task<List<LowStockProductDto>> GetLowStockProductsAsync(Guid storeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/inventory/stores/{storeId}/low-stock");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<LowStockProductDto>>();
                    if (data != null) return data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get low stock products from Inventory Service.");
            }
            return new List<LowStockProductDto>();
        }

        public async Task<List<PendingDeliveryPODto>> GetPendingShippedPOsAsync(Guid storeId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/purchase-orders/store/{storeId}/pending");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<PendingDeliveryPODto>>();
                    if (data != null) return data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get pending POs from Purchase Order Service.");
            }
            return new List<PendingDeliveryPODto>();
        }

        private class OrderMetricsResponse
        {
            public decimal RevenueToday { get; set; }
            public decimal RevenueThisWeek { get; set; }
            public decimal RevenueThisMonth { get; set; }
            public int TotalOrdersToday { get; set; }
            public List<RecentOrderDto> RecentOrders { get; set; } = new();
        }
    }
}
