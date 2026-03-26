using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class ApplicationFilterDto : PaginationRequest
    {
        public ApplicationStatus? Status { get; set; }
        public string? Region { get; set; }
        public string? Search { get; set; }
    }
}
