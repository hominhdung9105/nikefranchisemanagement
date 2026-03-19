using Franchise.Domain.Enums;

namespace Franchise.Application.Features.Common.Dtos;
{
    public class FranchiseeFilterDto
    {
        public FranchiseeStatus? Status { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
