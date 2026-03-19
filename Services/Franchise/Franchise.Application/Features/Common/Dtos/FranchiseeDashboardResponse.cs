namespace Franchise.Application.Features.Common.Dtos;
{
    public class FranchiseeDashboardResponse
    {
        public decimal GrossRevenue { get; set; }
        public decimal TotalRoyaltyFee { get; set; }
        public decimal NetRevenue { get; set; }
        public int OperationalStoresCount { get; set; }
        public int PendingPurchaseOrdersCount { get; set; }
        public List<MonthlyRevenue> RevenueByMonth { get; set; } = new();
    }

    public class MonthlyRevenue
    {
        public string Month { get; set; } = string.Empty; // Format: YYYY-MM
        public decimal Revenue { get; set; }
    }
}
