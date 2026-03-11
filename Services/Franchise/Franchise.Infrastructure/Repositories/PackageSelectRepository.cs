using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Franchise.Infrastructure.Repositories
{
    public class PackageSelectRepository : IPackageSelectionRepository
    {
        private readonly FranchiseDbContext _context;

        public PackageSelectRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<PackageSelection?> GetPackageByApplicationId(Guid applicationId)
        {
            return await _context.PackageSelections.FirstOrDefaultAsync(ps => ps.ApplicationId == applicationId);
        }

        public async Task<PackageSelection?> GetPackageByIdAsync(Guid id)
        {
            return await _context.PackageSelections.FindAsync(id);
        }
    }
}
