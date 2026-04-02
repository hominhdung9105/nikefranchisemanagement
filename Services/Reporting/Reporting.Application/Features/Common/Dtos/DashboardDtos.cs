namespace Reporting.Application.Features.Common.Dtos;

/// <summary>Dashboard tổng hợp cho Franchisee.</summary>
public class FranchiseeDashboardDto
{
    public int MonthsBack { get; set; }

    // ── Thẻ tóm tắt ──────────────────────────────────────────────────────────
    /// <summary>Tổng doanh thu tất cả store trong tháng hiện tại</summary>
    public decimal TotalRevenueThisMonth { get; set; }

    /// <summary>Tổng royalty fee phải nộp tháng này</summary>
    public decimal TotalRoyaltyFeeThisMonth { get; set; }

    /// <summary>Lợi nhuận thuần = TotalRevenueThisMonth - TotalRoyaltyFeeThisMonth</summary>
    public decimal NetProfitThisMonth { get; set; }

    /// <summary>Số store đang hoạt động (Operational)</summary>
    public int ActiveStoreCount { get; set; }

    /// <summary>Số Purchase Order đang chờ duyệt (Pending)</summary>
    public int PendingPurchaseOrderCount { get; set; }

    // ── Biểu đồ 6 tháng ──────────────────────────────────────────────────────
    /// <summary>Doanh thu theo từng tháng (6 tháng gần nhất)</summary>
    public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();

    // ── Breakdown ─────────────────────────────────────────────────────────────
    /// <summary>Doanh thu theo từng store</summary>
    public List<StoreRevenueDto> StoreRevenues { get; set; } = new();
}

public class MonthlyRevenueDto
{
    /// <summary>Tháng hiển thị (VD: "Tháng 3")</summary>
    public string Label { get; set; } = string.Empty;
    public int    Year  { get; set; }
    public int    Month { get; set; }

    public decimal TotalRevenue  { get; set; }
    public decimal TotalRoyalty  { get; set; }
    public decimal NetRevenue    { get; set; }
}

public class StoreRevenueDto
{
    public Guid    StoreId    { get; set; }
    public string  StoreName  { get; set; } = string.Empty;
    public decimal TotalRevenue  { get; set; }
    public decimal TotalRoyalty  { get; set; }
    public decimal NetRevenue    { get; set; }
}

public class AdminDashboardDto
{
    public int MonthsBack { get; set; }

    /// <summary>Tổng royalty thu được trong tháng</summary>
    public decimal TotalRoyaltyThisMonth { get; set; }

    /// <summary>Tổng royalty thu được năm nay</summary>
    public decimal TotalRoyaltyThisYear { get; set; }

    /// <summary>Tổng royalty lũy kế toàn thời gian</summary>
    public decimal TotalRoyaltyAllTime { get; set; }

    /// <summary>Số franchisee đang hoạt động</summary>
    public int ActiveFranchiseeCount { get; set; }

    /// <summary>Breakdown royalty theo từng franchisee</summary>
    public List<FranchiseeRoyaltySummaryDto> FranchiseeBreakdowns { get; set; } = new();
}

public class FranchiseeRoyaltySummaryDto
{
    public Guid     FranchiseeId   { get; set; }
    public string   FranchiseeName { get; set; } = string.Empty;
    public decimal  RoyaltyThisMonth { get; set; }
    public decimal  RoyaltyThisYear { get; set; }
    public decimal  RoyaltyTotal   { get; set; }
    public DateTime LastPaymentDate { get; set; }
}
