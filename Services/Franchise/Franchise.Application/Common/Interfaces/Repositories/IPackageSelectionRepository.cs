using Franchise.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Franchise.Application.Interface.Repositories
{
    public interface IPackageSelectionRepository
    {
        Task<PackageSelection?> GetPackageByApplicationId(Guid applicationId);
        Task<PackageSelection?> GetPackageByIdAsync(Guid id);
    }
}
