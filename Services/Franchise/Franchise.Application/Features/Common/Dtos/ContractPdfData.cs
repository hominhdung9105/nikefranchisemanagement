namespace Franchise.Application.Features.Common.Dtos
{
    public class ContractPdfData
    {
        // Contract Info
        public Guid ContractId { get; set; }
        public string ContractCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationMonths { get; set; }
        public decimal RoyaltyRate { get; set; }
        public string Region { get; set; } = string.Empty;

        // Franchisee Info
        public string FranchiseeFullName { get; set; } = string.Empty;
        public string FranchiseeEmail { get; set; } = string.Empty;
        public string FranchiseePhone { get; set; } = string.Empty;
        public string FranchiseeNationalId { get; set; } = string.Empty;

        // Application Info
        public string ApplicationCode { get; set; } = string.Empty;
        public string PreferredRegion { get; set; } = string.Empty;
        public string? BusinessExperience { get; set; }
        public decimal ExpectedCapital { get; set; }

        // Site Inspection Info (if available)
        public string? InspectionAddress { get; set; }
        public string? InspectionCity { get; set; }
        public decimal? InspectionArea { get; set; }
        public decimal? InspectionFrontWidth { get; set; }
        public bool? IsOwnedByApplicant { get; set; }
        public decimal? MonthlyRent { get; set; }
        public DateOnly? InspectionDate { get; set; }

        // Package Info
        public string PackageName { get; set; } = string.Empty;
        public decimal PackageFranchiseFee { get; set; }
        public string? PackageDescription { get; set; }
        public Guid SigningTokenId { get; set; }
        public string OriginalPdfFingerprint { get; set; } = string.Empty;
        public string HiddenPdfProof { get; set; } = string.Empty;
    }
}
