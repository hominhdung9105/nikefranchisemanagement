using Franchise.Domain.Entities;

namespace Franchise.Application.Interface.Repositories
{
    public interface IFranchisePackageRepository
    {
        Task<IEnumerable<FranchisePackage>> GetActivePackagesAsync();

    }
}
