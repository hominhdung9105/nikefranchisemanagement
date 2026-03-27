using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common;
using Shared.Common.Dtos;

namespace Reporting.Infrastructure.Services;

public class ReportingIntegrationService : IReportingIntegrationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ReportingIntegrationService> _logger;

    public ReportingIntegrationService(HttpClient httpClient, ILogger<ReportingIntegrationService> logger)
    {
        _httpClient = httpClient;
        _logger     = logger;
    }

    // ── Franchisee Dashboard ─────────────────────────────────────────────────

    /// <summary>Lấy tổng doanh thu + royalty tháng hiện tại của franchisee từ Order Service</summary>
    public async Task<FranchiseeMonthSummaryDto> GetFranchiseeCurrentMonthSummaryAsync(Guid franchiseeId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/orders/franchisee/{franchiseeId}/revenue?period=month");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<FranchiseeRevenueResponse>();
                if (data != null)
                    return new FranchiseeMonthSummaryDto
                    {
                        TotalRevenue = data.TotalAmount,
                        TotalRoyalty = data.TotalRoyaltyFee,
                        NetRevenue   = data.TotalNetRevenue
                    };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get franchisee current month summary from Order Service.");
        }
        return new FranchiseeMonthSummaryDto();
    }

    /// <summary>Lấy doanh thu theo tháng (6 tháng gần nhất) từ Order Service</summary>
    public async Task<List<MonthlyRevenueDto>> GetFranchiseeMonthlyRevenueAsync(Guid franchiseeId, int monthsBack = 6)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/orders/franchisee/{franchiseeId}/revenue/monthly?monthsBack={monthsBack}");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<List<MonthlyRevenueResponse>>();
                if (data != null)
                    return data.Select(r => new MonthlyRevenueDto
                    {
                        Label        = $"Tháng {r.Month}",
                        Year         = r.Year,
                        Month        = r.Month,
                        TotalRevenue = r.TotalAmount,
                        TotalRoyalty = r.TotalRoyaltyFee,
                        NetRevenue   = r.TotalNetRevenue
                    }).ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get franchisee monthly revenue from Order Service.");
        }
        return new List<MonthlyRevenueDto>();
    }

    /// <summary>Lấy doanh thu breakdown theo từng store từ Order Service</summary>
    public async Task<List<StoreRevenueDto>> GetFranchiseeRevenueByStoreAsync(Guid franchiseeId)
    {
        try
        {
            var revenueTask = _httpClient.GetAsync(
                $"/api/internal/orders/franchisee/{franchiseeId}/revenue/by-store");
            var storesTask = _httpClient.GetAsync(
                $"/api/internal/stores/franchisee/{franchiseeId}");

            await Task.WhenAll(revenueTask, storesTask);

            var response = await revenueTask;

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<List<StoreRevenueResponse>>();
                if (data != null)
                {
                    var storeNameMap = await BuildStoreNameMapAsync(await storesTask);

                    return data.Select(r => new StoreRevenueDto
                    {
                        StoreId      = r.StoreId,
                        StoreName    = !string.IsNullOrWhiteSpace(r.StoreName)
                            ? r.StoreName
                            : storeNameMap.GetValueOrDefault(r.StoreId, string.Empty),
                        TotalRevenue = r.TotalAmount,
                        TotalRoyalty = r.TotalRoyaltyFee,
                        NetRevenue   = r.TotalNetRevenue
                    }).ToList();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get franchisee revenue by store from Order Service.");
        }
        return new List<StoreRevenueDto>();
    }

    /// <summary>Lấy số store Operational từ Inventory Service</summary>
    public async Task<int> GetOperationalStoreCountAsync(Guid franchiseeId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/stores/franchisee/{franchiseeId}/count-operational");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<CountResponse>();
                if (data != null) return data.Count;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get operational store count from Inventory Service.");
        }
        return 0;
    }

    /// <summary>Lấy số PO đang Pending từ PurchaseOrder Service</summary>
    public async Task<int> GetPendingPurchaseOrderCountAsync(Guid franchiseeId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"/api/internal/purchase-orders/franchisee/{franchiseeId}/count?status=Submitted&pageSize=1");

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PagedCountResponse>();
                if (data != null) return data.TotalCount;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get pending PO count from PurchaseOrder Service.");
        }
        return 0;
    }

    // ── Manager Dashboard ────────────────────────────────────────────────────

    public async Task<Tuple<decimal, decimal, decimal, int, List<RecentOrderDto>>> GetStoreOrderMetricsAsync(Guid storeId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/internal/orders/metrics/{storeId}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<OrderMetricsResponse>();
                if (data != null)
                    return Tuple.Create(data.RevenueToday, data.RevenueThisWeek, data.RevenueThisMonth, data.TotalOrdersToday, data.RecentOrders);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get store order metrics from Order Service.");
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
                var data = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<LowStockProductDto>>>();
                if (data?.Data?.Items != null) return data.Data.Items.ToList();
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
            var response = await _httpClient.GetAsync($"/api/internal/purchase-orders/store/{storeId}/pending");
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

    // ── Admin Dashboard ──────────────────────────────────────────────────────

    public async Task<List<FranchiseeRoyaltySummaryDto>> GetAdminRoyaltySummaryAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/internal/royalties/summary");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<List<FranchiseeRoyaltySummaryDto>>();
                if (data != null) return data;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get royalty summary from Franchise Service.");
        }
        return new List<FranchiseeRoyaltySummaryDto>();
    }

    // ── Internal response models ─────────────────────────────────────────────

    private class FranchiseeRevenueResponse
    {
        public decimal TotalAmount     { get; set; }
        public decimal TotalRoyaltyFee { get; set; }
        public decimal TotalNetRevenue { get; set; }
    }

    private class MonthlyRevenueResponse
    {
        public int     Year            { get; set; }
        public int     Month           { get; set; }
        public decimal TotalAmount     { get; set; }
        public decimal TotalRoyaltyFee { get; set; }
        public decimal TotalNetRevenue { get; set; }
    }

    private class StoreRevenueResponse
    {
        public Guid    StoreId         { get; set; }
        public string  StoreName       { get; set; } = string.Empty;
        public decimal TotalAmount     { get; set; }
        public decimal TotalRoyaltyFee { get; set; }
        public decimal TotalNetRevenue { get; set; }
    }

    private class OrderMetricsResponse
    {
        public decimal          RevenueToday    { get; set; }
        public decimal          RevenueThisWeek { get; set; }
        public decimal          RevenueThisMonth { get; set; }
        public int              TotalOrdersToday { get; set; }
        public List<RecentOrderDto> RecentOrders { get; set; } = new();
    }

    private class CountResponse
    {
        public int Count { get; set; }
    }

    private class PagedCountResponse
    {
        public int TotalCount { get; set; }
    }

    private async Task<Dictionary<Guid, string>> BuildStoreNameMapAsync(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            return new Dictionary<Guid, string>();
        }

        var stores = await response.Content.ReadFromJsonAsync<List<StoreLookupResponse>>();
        if (stores == null || stores.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        return stores
            .Where(store => store.Id != Guid.Empty)
            .GroupBy(store => store.Id)
            .ToDictionary(group => group.Key, group => group.First().Name);
    }

    private class StoreLookupResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
