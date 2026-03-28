namespace Order.Application.DTOs;

/// <summary>Tổng doanh thu franchisee trong một period (month/week/...)</summary>
public class FranchiseeRevenueDto
{
    public decimal TotalAmount     { get; set; }
    public decimal TotalRoyaltyFee { get; set; }
    public decimal TotalNetRevenue { get; set; }
    public string  Period          { get; set; } = string.Empty;
}

/// <summary>Doanh thu theo từng tháng</summary>
public class MonthlyRevenueDto
{
    public int     Year            { get; set; }
    public int     Month           { get; set; }
    public decimal TotalAmount     { get; set; }
    public decimal TotalRoyaltyFee { get; set; }
    public decimal TotalNetRevenue { get; set; }
}

public class FranchiseeRevenueBreakdownDto
{
    public List<MonthlyRevenueDto> MonthlyRevenues { get; set; } = new();
}

/// <summary>Doanh thu theo từng store của franchisee</summary>
public class StoreRevenueDto
{
    public Guid    StoreId         { get; set; }
    public string  StoreName       { get; set; } = string.Empty;
    public decimal TotalAmount     { get; set; }
    public decimal TotalRoyaltyFee { get; set; }
    public decimal TotalNetRevenue { get; set; }
}

public class StoreRevenueBreakdownDto
{
    public List<StoreRevenueDto> StoreRevenues { get; set; } = new();
}
