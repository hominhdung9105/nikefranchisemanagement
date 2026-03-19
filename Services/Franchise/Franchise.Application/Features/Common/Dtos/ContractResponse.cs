namespace Franchise.Application.Features.Common.Dtos;
{
    public class ContractResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public Guid FranchiseeId { get; set; }
        public string FranchiseeName { get; set; } = string.Empty;
        public decimal RoyaltyRate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Region { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
