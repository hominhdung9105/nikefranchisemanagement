using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos;
{
    public class ConsultantDashboardResponse
    {
        public int TotalApplications { get; set; }
        public int SuccessfulApplications { get; set; }
        public int PendingAppointments { get; set; }

        public PagedResult<ConsultantWorkloadItem> WorkloadSummary { get; set; } = new();
    }

    public class ConsultantWorkloadItem
    {
        public Guid ApplicationId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public DateTime? AssignedAt { get; set; }
    }
}
