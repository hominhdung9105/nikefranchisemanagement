namespace Order.Application.DTOs
{
    public class FranchiseeRevenueDto
    {
        public decimal TotalRevenue { get; set; }
        public string Period { get; set; } = string.Empty;
    }

    public class MonthlyRevenueDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class FranchiseeRevenueBreakdownDto
    {
        public List<MonthlyRevenueDto> MonthlyRevenues { get; set; } = new();
    }
}
