using Franchise.Application.Features.Common.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IFranchisePackageService
    {
        Task<IEnumerable<FranchisePackageDto>> GetActivePackagesAsync();
        Task<IEnumerable<FranchisePackageDto>> GetEligiblePackagesAsync(decimal expectedCapital);
    }
}
