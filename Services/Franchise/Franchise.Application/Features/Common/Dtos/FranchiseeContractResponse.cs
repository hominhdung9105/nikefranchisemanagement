using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class FranchiseeContractResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string PackageName { get; set; } = string.Empty;
        public decimal RoyaltyRate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class ContractFilterDto : PaginationRequest
    {
        public string? Status { get; set; }
        public string? Search { get; set; }
    }
}
