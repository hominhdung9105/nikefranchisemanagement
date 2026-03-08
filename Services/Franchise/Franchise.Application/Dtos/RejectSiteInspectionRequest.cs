namespace Franchise.Application.Dtos
{
    public class RejectSiteInspectionRequest
    {
        /// <summary>Required reason for rejection.</summary>
        public string AdminReviewNote { get; set; } = string.Empty;
    }
}
