using IAM.Application.Common.Interfaces.Repositories;
using IAM.Domain.Entities;
using IAM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Repositories;

public class FranchiseeProfileRepository : IFranchiseeProfileRepository
{
    private readonly IAMDbContext _context;

    public FranchiseeProfileRepository(IAMDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(FranchiseeProfile profile)
    {
        await _context.FranchiseeProfiles.AddAsync(profile);
    }

    public async Task<FranchiseeProfile?> GetByUserIdAsync(Guid userId)
        => await _context.FranchiseeProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task<FranchiseeProfile?> GetByFranchiseeIdAsync(Guid franchiseeId)
        => await _context.FranchiseeProfiles.FirstOrDefaultAsync(p => p.FranchiseeId == franchiseeId);

    public async Task<bool> UpdateStoreIdAsync(Guid franchiseeId, Guid storeId)
    {
        var profile = await _context.FranchiseeProfiles
            .FirstOrDefaultAsync(p => p.FranchiseeId == franchiseeId);
        if (profile == null) return false;

        profile.StoreId = storeId;
        await _context.SaveChangesAsync();
        return true;
    }
}
