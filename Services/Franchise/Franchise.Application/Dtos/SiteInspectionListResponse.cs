namespace Franchise.Application.Dtos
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
}
