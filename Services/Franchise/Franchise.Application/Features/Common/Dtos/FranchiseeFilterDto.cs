using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class FranchiseeFilterDto : PaginationRequest
    {
        public FranchiseeStatus? Status { get; set; }
        public string? Search { get; set; }
    }
}
