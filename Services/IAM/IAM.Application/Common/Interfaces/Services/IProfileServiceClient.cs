using IAM.Application.Features.Common.Dtos.ProfileDtos;

namespace IAM.Application.Common.Interfaces.Services;

public interface IProfileServiceClient
{
    Task<ProfileSummaryDto?> GetProfileSummaryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<Guid, ProfileSummaryDto>> GetProfileSummariesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StaffProfileDto>> GetStaffProfilesByStoreIdsAsync(
        IReadOnlyCollection<Guid> storeIds,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StaffProfileDto>> GetStaffProfilesByFranchiseeAsync(
        Guid franchiseeId,
        CancellationToken cancellationToken = default);
    Task<bool> CheckStoreMembershipAsync(
        Guid userId,
        Guid storeId,
        CancellationToken cancellationToken = default);
    Task<bool> UpsertStaffProfileAsync(
        Guid userId,
        Guid storeId,
        Guid? franchiseeId,
        string fullName,
        string position,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateStaffProfileAsync(
        Guid userId,
        string? fullName,
        Guid? storeId,
        string? position,
        CancellationToken cancellationToken = default);
    Task<bool> UpsertFranchiseeProfileAsync(
        Guid userId,
        Guid franchiseeId,
        string fullName,
        string? phoneNumber,
        string? nationalId,
        CancellationToken cancellationToken = default);
    Task<bool> LinkFranchiseeStoreAsync(
        Guid franchiseeId,
        Guid storeId,
        CancellationToken cancellationToken = default);
}
