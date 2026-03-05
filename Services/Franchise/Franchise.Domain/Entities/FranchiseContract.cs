using Franchise.Domain.Enums;

namespace Franchise.Domain.Entities
{
    public class FranchiseContract
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        public Guid FranchiseeId { get; set; }
        public decimal RoyaltyRate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Region { get; set; } = null!;
        public ContractStatus Status { get; set; } = ContractStatus.Sent;
        public DateTime? SignedAt { get; set; }

        // Cross-service reference to IAM.Users (Admin HQ)
        public Guid CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Franchisee Franchisee { get; set; } = null!;
        public ICollection<RoyaltyTransaction> RoyaltyTransactions { get; set; } = new List<RoyaltyTransaction>();
    }
}
