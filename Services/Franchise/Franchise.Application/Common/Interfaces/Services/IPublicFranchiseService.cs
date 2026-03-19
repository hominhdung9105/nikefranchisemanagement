using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IPublicFranchiseService
    {
        Task<ApiResponse<CreateFranchiseApplicationResponse>> CreateApplicationAsync(CreateFranchiseApplicationRequest request);
    }
}
