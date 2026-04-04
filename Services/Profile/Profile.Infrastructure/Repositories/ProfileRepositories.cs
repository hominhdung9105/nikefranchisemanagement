using Microsoft.EntityFrameworkCore;
using Profile.Application.Common.Interfaces.Repositories;
using Profile.Domain.Entities;
using Profile.Infrastructure.Persistence;

namespace Profile.Infrastructure.Repositories;

public class StaffProfileRepository : IStaffProfileRepository
{
    private readonly ProfileDbContext _context;

    public StaffProfileRepository(ProfileDbContext context) => _context = context;

    public async Task<StaffProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<StaffProfile>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.AsNoTracking().Where(x => userIds.Contains(x.UserId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<StaffProfile>> GetByStoreIdsAsync(
        IReadOnlyCollection<Guid> storeIds,
        CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.AsNoTracking().Where(x => storeIds.Contains(x.StoreId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<StaffProfile>> GetByFranchiseeIdAsync(
        Guid franchiseeId,
        CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.AsNoTracking().Where(x => x.FranchiseeId == franchiseeId).ToListAsync(cancellationToken);

    public async Task<bool> IsUserAssignedToStoreAsync(
        Guid userId,
        Guid storeId,
        CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.AnyAsync(x => x.UserId == userId && x.StoreId == storeId, cancellationToken);

    public async Task AddAsync(StaffProfile profile, CancellationToken cancellationToken = default)
        => await _context.StaffProfiles.AddAsync(profile, cancellationToken);
}

public class FranchiseeProfileRepository : IFranchiseeProfileRepository
{
    private readonly ProfileDbContext _context;

    public FranchiseeProfileRepository(ProfileDbContext context) => _context = context;

    public async Task<FranchiseeProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.FranchiseeProfiles.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<FranchiseeProfile?> GetByFranchiseeIdAsync(Guid franchiseeId, CancellationToken cancellationToken = default)
        => await _context.FranchiseeProfiles.FirstOrDefaultAsync(x => x.FranchiseeId == franchiseeId, cancellationToken);

    public async Task<IReadOnlyList<FranchiseeProfile>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken = default)
        => await _context.FranchiseeProfiles.AsNoTracking().Where(x => userIds.Contains(x.UserId)).ToListAsync(cancellationToken);

    public async Task AddAsync(FranchiseeProfile profile, CancellationToken cancellationToken = default)
        => await _context.FranchiseeProfiles.AddAsync(profile, cancellationToken);
}

public class SystemProfileRepository : ISystemProfileRepository
{
    private readonly ProfileDbContext _context;

    public SystemProfileRepository(ProfileDbContext context) => _context = context;

    public async Task<SystemProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.SystemProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<SystemProfile>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken = default)
        => await _context.SystemProfiles.AsNoTracking().Where(x => userIds.Contains(x.UserId)).ToListAsync(cancellationToken);
}

public class InspectorProfileRepository : IInspectorProfileRepository
{
    private readonly ProfileDbContext _context;

    public InspectorProfileRepository(ProfileDbContext context) => _context = context;

    public async Task<InspectorProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.InspectorProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<InspectorProfile>> GetActiveByRegionAsync(
        string region,
        CancellationToken cancellationToken = default)
    {
        var normalizedRegion = region.Trim();
        return await _context.InspectorProfiles
            .AsNoTracking()
            .Where(x => x.IsActive && x.Region == normalizedRegion)
            .OrderBy(x => x.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(InspectorProfile profile, CancellationToken cancellationToken = default)
        => await _context.InspectorProfiles.AddAsync(profile, cancellationToken);
}

public class ConsultantProfileRepository : IConsultantProfileRepository
{
    private readonly ProfileDbContext _context;

    public ConsultantProfileRepository(ProfileDbContext context) => _context = context;

    public async Task<ConsultantProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ConsultantProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<ConsultantProfile>> GetActiveByRegionAsync(
        string region,
        CancellationToken cancellationToken = default)
    {
        var normalizedRegion = region.Trim();
        return await _context.ConsultantProfiles
            .AsNoTracking()
            .Where(x => x.IsActive && x.Region == normalizedRegion)
            .OrderBy(x => x.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(ConsultantProfile profile, CancellationToken cancellationToken = default)
        => await _context.ConsultantProfiles.AddAsync(profile, cancellationToken);
}

public class UnitOfWork : IUnitOfWork
{
    private readonly ProfileDbContext _context;

    public UnitOfWork(ProfileDbContext context)
    {
        _context = context;
        StaffProfiles = new StaffProfileRepository(_context);
        FranchiseeProfiles = new FranchiseeProfileRepository(_context);
        SystemProfiles = new SystemProfileRepository(_context);
        InspectorProfiles = new InspectorProfileRepository(_context);
        ConsultantProfiles = new ConsultantProfileRepository(_context);
    }

    public IStaffProfileRepository StaffProfiles { get; }
    public IFranchiseeProfileRepository FranchiseeProfiles { get; }
    public ISystemProfileRepository SystemProfiles { get; }
    public IInspectorProfileRepository InspectorProfiles { get; }
    public IConsultantProfileRepository ConsultantProfiles { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
