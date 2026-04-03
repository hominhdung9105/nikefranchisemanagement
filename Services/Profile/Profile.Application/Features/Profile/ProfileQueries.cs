using MediatR;
using Profile.Application.Common.Interfaces.Repositories;
using Profile.Application.Features.Common.Dtos;
using Shared.Common;

namespace Profile.Application.Features.Profile;

public class GetProfileSummariesByUserIdsQueryHandler
    : IRequestHandler<GetProfileSummariesByUserIdsQuery, ApiResponse<List<ProfileSummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProfileSummariesByUserIdsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<List<ProfileSummaryDto>>> Handle(
        GetProfileSummariesByUserIdsQuery request,
        CancellationToken cancellationToken)
    {
        var userIds = request.UserIds.Where(x => x != Guid.Empty).Distinct().ToArray();
        if (userIds.Length == 0)
            return ApiResponse<List<ProfileSummaryDto>>.Success(new List<ProfileSummaryDto>());

        var staffProfiles = await _unitOfWork.StaffProfiles.GetByUserIdsAsync(userIds, cancellationToken);
        var franchiseeProfiles = await _unitOfWork.FranchiseeProfiles.GetByUserIdsAsync(userIds, cancellationToken);
        var systemProfiles = await _unitOfWork.SystemProfiles.GetByUserIdsAsync(userIds, cancellationToken);

        var staffMap = staffProfiles.ToDictionary(x => x.UserId);
        var franchiseeMap = franchiseeProfiles.ToDictionary(x => x.UserId);
        var systemMap = systemProfiles.ToDictionary(x => x.UserId);

        var summaries = userIds.Select(userId =>
        {
            staffMap.TryGetValue(userId, out var staff);
            franchiseeMap.TryGetValue(userId, out var franchisee);
            systemMap.TryGetValue(userId, out var system);

            return new ProfileSummaryDto
            {
                UserId = userId,
                FullName = system?.FullName ?? staff?.FullName ?? franchisee?.FullName,
                PreferredRegion = system?.PreferredRegion,
                StoreId = staff?.StoreId ?? franchisee?.StoreId,
                FranchiseeId = staff?.FranchiseeId ?? franchisee?.FranchiseeId,
                Position = staff?.Position.ToString()
            };
        }).ToList();

        return ApiResponse<List<ProfileSummaryDto>>.Success(summaries);
    }
}

public class GetStaffByStoreIdsQueryHandler
    : IRequestHandler<GetStaffByStoreIdsQuery, ApiResponse<List<StaffProfileResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStaffByStoreIdsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<List<StaffProfileResponseDto>>> Handle(
        GetStaffByStoreIdsQuery request,
        CancellationToken cancellationToken)
    {
        var storeIds = request.StoreIds.Where(x => x != Guid.Empty).Distinct().ToArray();
        if (storeIds.Length == 0)
            return ApiResponse<List<StaffProfileResponseDto>>.Success(new List<StaffProfileResponseDto>());

        var profiles = await _unitOfWork.StaffProfiles.GetByStoreIdsAsync(storeIds, cancellationToken);
        return ApiResponse<List<StaffProfileResponseDto>>.Success(
            profiles.OrderByDescending(x => x.AssignedAt).Select(x => new StaffProfileResponseDto
            {
                UserId = x.UserId,
                StoreId = x.StoreId,
                FranchiseeId = x.FranchiseeId,
                FullName = x.FullName,
                Position = x.Position.ToString(),
                AssignedAt = x.AssignedAt
            }).ToList());
    }
}

public class GetStaffByFranchiseeQueryHandler
    : IRequestHandler<GetStaffByFranchiseeQuery, ApiResponse<List<StaffProfileResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStaffByFranchiseeQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<List<StaffProfileResponseDto>>> Handle(
        GetStaffByFranchiseeQuery request,
        CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.StaffProfiles.GetByFranchiseeIdAsync(request.FranchiseeId, cancellationToken);
        return ApiResponse<List<StaffProfileResponseDto>>.Success(
            profiles.OrderByDescending(x => x.AssignedAt).Select(x => new StaffProfileResponseDto
            {
                UserId = x.UserId,
                StoreId = x.StoreId,
                FranchiseeId = x.FranchiseeId,
                FullName = x.FullName,
                Position = x.Position.ToString(),
                AssignedAt = x.AssignedAt
            }).ToList());
    }
}

public class CheckStoreMembershipQueryHandler
    : IRequestHandler<CheckStoreMembershipQuery, ApiResponse<StoreMembershipCheckResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckStoreMembershipQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<StoreMembershipCheckResponseDto>> Handle(
        CheckStoreMembershipQuery request,
        CancellationToken cancellationToken)
    {
        var isMember = request.UserId != Guid.Empty
            && request.StoreId != Guid.Empty
            && await _unitOfWork.StaffProfiles.IsUserAssignedToStoreAsync(
                request.UserId,
                request.StoreId,
                cancellationToken);

        return ApiResponse<StoreMembershipCheckResponseDto>.Success(new StoreMembershipCheckResponseDto
        {
            IsMember = isMember
        });
    }
}

public class GetActiveInspectorProfilesByRegionQueryHandler
    : IRequestHandler<GetActiveInspectorProfilesByRegionQuery, ApiResponse<List<InspectorProfileResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetActiveInspectorProfilesByRegionQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<List<InspectorProfileResponseDto>>> Handle(
        GetActiveInspectorProfilesByRegionQuery request,
        CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.InspectorProfiles.GetActiveByRegionAsync(request.Region, cancellationToken);

        return ApiResponse<List<InspectorProfileResponseDto>>.Success(
            profiles.Select(x => new InspectorProfileResponseDto
            {
                UserId = x.UserId,
                Region = x.Region,
                IsActive = x.IsActive,
                MaxActiveStores = x.MaxActiveStores
            }).ToList());
    }
}

public class GetConsultantProfileQueryHandler
    : IRequestHandler<GetConsultantProfileQuery, ApiResponse<ConsultantProfileResponseDto?>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetConsultantProfileQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ConsultantProfileResponseDto?>> Handle(
        GetConsultantProfileQuery request,
        CancellationToken cancellationToken)
    {
        if (request.ConsultantId == Guid.Empty)
            return ApiResponse<ConsultantProfileResponseDto?>.Success(null);

        var profile = await _unitOfWork.ConsultantProfiles.GetByUserIdAsync(request.ConsultantId, cancellationToken);
        if (profile == null)
            return ApiResponse<ConsultantProfileResponseDto?>.Success(null);

        return ApiResponse<ConsultantProfileResponseDto?>.Success(new ConsultantProfileResponseDto
        {
            UserId = profile.UserId,
            Region = profile.Region,
            IsActive = profile.IsActive,
            MaxActiveApplications = profile.MaxActiveApplications
        });
    }
}

public class GetActiveConsultantProfilesByRegionQueryHandler
    : IRequestHandler<GetActiveConsultantProfilesByRegionQuery, ApiResponse<List<ConsultantProfileResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetActiveConsultantProfilesByRegionQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<List<ConsultantProfileResponseDto>>> Handle(
        GetActiveConsultantProfilesByRegionQuery request,
        CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.ConsultantProfiles.GetActiveByRegionAsync(request.Region, cancellationToken);

        return ApiResponse<List<ConsultantProfileResponseDto>>.Success(
            profiles.Select(x => new ConsultantProfileResponseDto
            {
                UserId = x.UserId,
                Region = x.Region,
                IsActive = x.IsActive,
                MaxActiveApplications = x.MaxActiveApplications
            }).ToList());
    }
}
