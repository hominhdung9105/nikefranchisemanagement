using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class ApplicationPoolFilterDto : PaginationRequest
    {
        public string? Region { get; set; }
    }
}
