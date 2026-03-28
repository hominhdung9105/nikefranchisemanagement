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
        public string? ContractFileUrl { get; set; }       // File PDF gốc hệ thống tạo ra
        public string? SignedContractFileUrl { get; set; } // File PDF khách hàng đã ký trả lại

        public ContractStatus Status { get; set; } = ContractStatus.Drafted;

        // Franchisee signature
        public DateTime? FranchiseeSignedAt { get; set; }
        public string? FranchiseeSignatureData { get; set; }

        // Admin signature
        public DateTime? AdminSignedAt { get; set; }
        public string? AdminSignatureData { get; set; }

        // Cross-service reference to IAM.Users (Admin who created / signed)
        public Guid CreatedBy { get; set; }
        public Guid? SignedBy { get; set; }

        public string? RejectReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Franchisee Franchisee { get; set; } = null!;
        public PackageSelection PackageSelection { get; set; } = null!;
        public ICollection<RoyaltyTransaction> RoyaltyTransactions { get; set; } = new List<RoyaltyTransaction>();
    }
}
