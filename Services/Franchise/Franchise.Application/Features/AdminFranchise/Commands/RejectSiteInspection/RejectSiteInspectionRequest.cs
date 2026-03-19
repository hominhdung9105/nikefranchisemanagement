namespace Franchise.Application.Features.AdminFranchise.Commands.RejectSiteInspection;
{
    public class RejectSiteInspectionRequest
    {
        /// <summary>Required reason for rejection.</summary>
        public string? AdminReviewNote { get; set; }
    }
}
