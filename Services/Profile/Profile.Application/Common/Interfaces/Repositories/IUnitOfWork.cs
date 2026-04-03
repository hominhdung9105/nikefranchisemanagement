using Profile.Domain.Entities;

namespace Profile.Application.Common.Interfaces.Repositories;

public interface IStaffProfileRepository
{
    Task<StaffProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StaffProfile>> GetByUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StaffProfile>> GetByStoreIdsAsync(IReadOnlyCollection<Guid> storeIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StaffProfile>> GetByFranchiseeIdAsync(Guid franchiseeId, CancellationToken cancellationToken = default);
    Task<bool> IsUserAssignedToStoreAsync(Guid userId, Guid storeId, CancellationToken cancellationToken = default);
    Task AddAsync(StaffProfile profile, CancellationToken cancellationToken = default);
}

public interface IFranchiseeProfileRepository
{
    Task<FranchiseeProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FranchiseeProfile?> GetByFranchiseeIdAsync(Guid franchiseeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FranchiseeProfile>> GetByUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
    Task AddAsync(FranchiseeProfile profile, CancellationToken cancellationToken = default);
}

public interface ISystemProfileRepository
{
    Task<SystemProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SystemProfile>> GetByUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
}

public interface IInspectorProfileRepository
{
    Task<InspectorProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InspectorProfile>> GetActiveByRegionAsync(string region, CancellationToken cancellationToken = default);
    Task AddAsync(InspectorProfile profile, CancellationToken cancellationToken = default);
}

public interface IConsultantProfileRepository
{
    Task<ConsultantProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConsultantProfile>> GetActiveByRegionAsync(string region, CancellationToken cancellationToken = default);
    Task AddAsync(ConsultantProfile profile, CancellationToken cancellationToken = default);
}

public interface IUnitOfWork : IDisposable
{
    IStaffProfileRepository StaffProfiles { get; }
    IFranchiseeProfileRepository FranchiseeProfiles { get; }
    ISystemProfileRepository SystemProfiles { get; }
    IInspectorProfileRepository InspectorProfiles { get; }
    IConsultantProfileRepository ConsultantProfiles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
