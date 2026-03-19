namespace Franchise.Application.Features.Common.Dtos;
{
    public class SiteInspectionListResponse
    {
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }
        public string ApplicationCode { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public DateOnly InspectionDate { get; set; }
        public Guid InspectedBy { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class SiteInspectionDetailResponse
    {
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }
        public string ApplicationCode { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public DateOnly InspectionDate { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public decimal? FrontWidth { get; set; }
        public bool IsOwnedByApplicant { get; set; }
        public decimal? MonthlyRent { get; set; }
        public string? Notes { get; set; }
        public List<string> Images { get; set; } = new();
        public string Status { get; set; } = string.Empty;
        public Guid InspectedBy { get; set; }
        public Guid? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? AdminReviewNote { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
