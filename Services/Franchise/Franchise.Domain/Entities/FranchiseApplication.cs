using Franchise.Domain.Enums;

namespace Franchise.Domain.Entities
{
    public class FranchiseApplication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? BusinessExperience { get; set; }
        public decimal ExpectedCapital { get; set; }
        public string PreferredRegion { get; set; } = null!;
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        // Cross-service reference to IAM.Users (Admin HQ)
        public Guid? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public Franchisee? Franchisee { get; set; }
    }
}
