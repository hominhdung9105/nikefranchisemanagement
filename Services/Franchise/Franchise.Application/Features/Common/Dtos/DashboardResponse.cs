namespace Franchise.Application.Features.Common.Dtos;
{
    public class DashboardResponse
    {
        public int TotalActiveFranchisees { get; set; }
        public int TotalPendingApplications { get; set; }
        public decimal TotalRoyaltyThisMonth { get; set; }
    }
}
