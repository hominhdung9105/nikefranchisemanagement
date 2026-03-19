namespace Franchise.Application.Features.Consultant.Commands.CreateSiteInspection;
{
    public class CreateSiteInspectionRequest
    {
        public DateOnly InspectionDate { get; set; }
        public string AddressLine { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Region { get; set; } = null!;
        public decimal Area { get; set; }
        public decimal? FrontWidth { get; set; }
        public bool IsOwnedByApplicant { get; set; }
        public decimal? MonthlyRent { get; set; }
        public string? Notes { get; set; }

        public List<string> Images { get; set; } = new();
    }
}

