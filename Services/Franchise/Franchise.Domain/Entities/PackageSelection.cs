namespace Franchise.Domain.Entities
{
    public class PackageSelection
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }
        public Guid PackageId { get; set; }

        public decimal ProposedRoyaltyRate { get; set; }  // 5–20%
        public int ProposedDurationMonths { get; set; }
        public string? Notes { get; set; }

        // Cross-service reference to IAM.Users (Consultant who selected)
        public Guid SelectedBy { get; set; }
        public DateTime SelectedAt { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public FranchiseApplication Application { get; set; } = null!;
        public FranchisePackage Package { get; set; } = null!;
        public FranchiseContract? Contract { get; set; }
    }
}
