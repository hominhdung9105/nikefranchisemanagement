namespace Franchise.Application.Features.Common.Dtos;

public class FranchiseeRoyaltyAggregateDto
{
    public Guid FranchiseeId { get; set; }
    public decimal RoyaltyThisMonth { get; set; }
    public decimal RoyaltyThisYear { get; set; }
    public decimal RoyaltyTotal { get; set; }
    public DateTime? LastPaymentDate { get; set; }
}

public class FranchiseeRoyaltySummaryItemDto
{
    public Guid FranchiseeId { get; set; }
    public string FranchiseeName { get; set; } = string.Empty;
    public decimal RoyaltyThisMonth { get; set; }
    public decimal RoyaltyThisYear { get; set; }
    public decimal RoyaltyTotal { get; set; }
    public DateTime LastPaymentDate { get; set; }
}

public class QuarterlyRevenueShareAggregateDto
{
    public Guid FranchiseeId { get; set; }
    public int Year { get; set; }
    public int QuarterNumber { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal NegotiatedRate { get; set; }
    public decimal AdminRevenue { get; set; }
}

public class QuarterlyRevenueShareItemDto
{
    public string Id { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string FranchiseeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int QuarterNumber { get; set; }
    public string Quarter { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public decimal NegotiatedRate { get; set; }
    public decimal AdminRevenue { get; set; }
}
