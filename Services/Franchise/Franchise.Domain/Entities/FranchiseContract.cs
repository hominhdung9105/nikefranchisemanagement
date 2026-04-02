using Franchise.Domain.Enums;

namespace Franchise.Domain.Entities
{
    public class FranchiseContract
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty; // FC-{YYYY}-{SEQ:000}

        public Guid FranchiseeId { get; set; }

        // Links back to the package selection that triggered this contract
        public Guid PackageSelectionId { get; set; }

        public decimal RoyaltyRate { get; set; }
        public int DurationMonths { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Region { get; set; } = null!;
        public string? ContractFileUrl { get; set; }
        public string? SignedContractFileUrl { get; set; }
        public Guid SigningTokenId { get; set; }
        public DateTime? SigningTokenExpiresAt { get; set; }
        public DateTime? SigningTokenUsedAt { get; set; }
        public string? SigningOtpHash { get; set; }
        public DateTime? SigningOtpExpiresAt { get; set; }
        public DateTime? SigningOtpRequestedAt { get; set; }
        public DateTime? SigningOtpVerifiedAt { get; set; }
        public Guid? SigningOtpVerificationId { get; set; }
        public DateTime? SigningOtpVerificationExpiresAt { get; set; }
        public string? OriginalPdfHash { get; set; }
        public string? OriginalPdfFingerprint { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Drafted;

        public DateTime? FranchiseeSignedAt { get; set; }
        public string? FranchiseeSignatureData { get; set; }

        public DateTime? AdminSignedAt { get; set; }
        public string? AdminSignatureData { get; set; }

        public Guid CreatedBy { get; set; }
        public Guid? SignedBy { get; set; }

        public string? RejectReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public Franchisee Franchisee { get; set; } = null!;
        public PackageSelection PackageSelection { get; set; } = null!;
        public ICollection<RoyaltyTransaction> RoyaltyTransactions { get; set; } = new List<RoyaltyTransaction>();
    }
}
