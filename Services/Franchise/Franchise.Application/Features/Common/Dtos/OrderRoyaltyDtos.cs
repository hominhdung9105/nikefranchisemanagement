namespace Franchise.Application.Features.Common.Dtos;
{
    public class ActiveContractRateResponse
    {
        public Guid FranchiseeId { get; set; }
        public Guid ContractId { get; set; }
        public decimal RoyaltyRate { get; set; }
    }

    public class CreateRoyaltyTransactionRequest
    {
        public Guid FranchiseeId { get; set; }
        public Guid ReferenceId { get; set; }
        public decimal RoyaltyFee { get; set; }
        public string Period { get; set; } = string.Empty;
    }

    public class CreateRoyaltyTransactionResponse
    {
        public Guid Id { get; set; }
        public Guid FranchiseeId { get; set; }
        public Guid ContractId { get; set; }
        public Guid OrderId { get; set; }
        public decimal RoyaltyRate { get; set; }
        public decimal RoyaltyAmount { get; set; }
        public string Period { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
