using Franchise.Application.DTOs;

namespace Franchise.Application.Interface.Services
{
    public interface IFranchisePackageService
    {
        Task<IEnumerable<FranchisePackageDto>> GetActivePackagesAsync();
    }
}
