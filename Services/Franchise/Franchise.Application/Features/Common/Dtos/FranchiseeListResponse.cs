namespace Franchise.Application.Features.Common.Dtos;
{
    public class FranchiseeListResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal? RoyaltyRate { get; set; }
        public int TotalStores { get; set; }
    }
}
