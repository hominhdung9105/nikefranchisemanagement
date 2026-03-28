namespace Franchise.Application.Features.Common.Dtos
{
    public class FranchisePackageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal MinArea { get; set; }
        public decimal MinCapital { get; set; }
        public decimal FranchiseFee { get; set; }
        public decimal RoyaltyRate { get; set; }
        public int ContractDurationMonths { get; set; }
        public string AllowedRegions { get; set; } = "[]";
        public bool IsEligible { get; set; } = true;
    }
}
