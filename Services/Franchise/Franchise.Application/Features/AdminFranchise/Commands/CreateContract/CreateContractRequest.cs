namespace Franchise.Application.Features.AdminFranchise.Commands.CreateContract;
{
    public class CreateContractRequest
    {
        public Guid FranchiseeId { get; set; }
        public Guid ApplicationId { get; set; }
        //public decimal RoyaltyRate { get; set; }
        public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; } 
        public string Region { get; set; } = string.Empty;
    }
}
