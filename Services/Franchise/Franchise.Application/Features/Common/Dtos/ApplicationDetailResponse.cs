namespace Franchise.Application.Features.Common.Dtos;
{
    public class ApplicationDetailResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? BusinessExperience { get; set; }
        public decimal ExpectedCapital { get; set; }
        public string PreferredRegion { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Guid? FranchiseeId { get; set; }
        public decimal? ProposedRoyaltyRate { get; set; }
        public int? ProposedDurationMonths { get; set; }
        public string? PackageSelectionNote { get; set; }
        public Guid? PackageSelectionSelectedBy { get; set; }
        public DateTime? PackageSelectionSelectedAt { get; set; }
        public DateTime? PackageSelectionCreatedAt { get; set; }
    }
}
