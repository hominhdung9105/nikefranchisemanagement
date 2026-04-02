using Franchise.Domain.Enums;

namespace Franchise.Domain.Entities
{
    public class Franchisee
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }

        // Cross-service reference to IAM.Users
        public Guid? UserId { get; set; }

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public FranchiseeStatus Status { get; set; } = FranchiseeStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public FranchiseApplication Application { get; set; } = null!;
        public ICollection<FranchiseContract> Contracts { get; set; } = new List<FranchiseContract>();
        public ICollection<RoyaltyTransaction> RoyaltyTransactions { get; set; } = new List<RoyaltyTransaction>();
    }
}
