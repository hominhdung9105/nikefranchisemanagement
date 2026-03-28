using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class SiteInspectionFilterDto : PaginationRequest
    {
        public InspectionStatus? Status { get; set; }
        public string? Region { get; set; }
        public string? Search { get; set; }
    }
}
