namespace Reporting.Application.DTOs
{
    public class FranchiseeDashboardDto
    {
        /// <summary>Doanh thu bán hàng theo kỳ</summary>
        public decimal RevenueToday { get; set; }
        public decimal RevenueThisWeek { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public int TotalOrdersToday { get; set; }

        /// <summary>Tổng royalty/fee đã trả cho Admin tháng này</summary>
        public decimal RoyaltyPaidThisMonth { get; set; }

        /// <summary>Tổng royalty/fee đã trả lũy kế</summary>
        public decimal TotalRoyaltyPaid { get; set; }

        /// <summary>Sản phẩm sắp hết hàng trong store</summary>
        public List<LowStockProductDto> LowStockProducts { get; set; } = new();

        /// <summary>Đơn hàng gần đây</summary>
        public List<RecentOrderDto> RecentOrders { get; set; } = new();
    }

    public class AdminDashboardDto
    {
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
        public Guid FranchiseeId { get; set; }
        public string FranchiseeName { get; set; } = string.Empty;
        public decimal RoyaltyThisMonth { get; set; }
        public decimal RoyaltyTotal { get; set; }
        public DateTime LastPaymentDate { get; set; }
    }
}
