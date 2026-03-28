using Franchise.Domain.Enums;

namespace Franchise.Domain.Entities
{
    public class SiteInspection
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }

        public DateOnly InspectionDate { get; set; }
        public string AddressLine { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Region { get; set; } = null!;
        public decimal Area { get; set; }          // m²
        public decimal? FrontWidth { get; set; }   // m
        public bool IsOwnedByApplicant { get; set; }
        public decimal? MonthlyRent { get; set; }  // VND
        public string? Notes { get; set; }

        // JSON array of image URLs
        public string Images { get; set; } = "[]";

        public InspectionStatus Status { get; set; } = InspectionStatus.Pending;

        // Admin review
        public Guid? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? AdminReviewNote { get; set; }

        // Cross-service reference to IAM.Users (Consultant who submitted)
        public Guid InspectedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public FranchiseApplication Application { get; set; } = null!;
    }
}
