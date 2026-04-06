using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos;

public class AdminContractListItemResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid FranchiseeId { get; set; }
    public string FranchiseeName { get; set; } = string.Empty;
    public string FranchiseeEmail { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public decimal RoyaltyRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Region { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdminContractDetailResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid FranchiseeId { get; set; }
    public string FranchiseeName { get; set; } = string.Empty;
    public string FranchiseeEmail { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public decimal RoyaltyRate { get; set; }
    public int DurationMonths { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Region { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ContractFileUrl { get; set; }
    public string? SignedContractFileUrl { get; set; }
    public string? RejectReason { get; set; }
    public DateTime? FranchiseeSignedAt { get; set; }
    public DateTime? AdminSignedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
