using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace IAM.Application.Features.User.Queries.GetStaffByStores;

public class GetStaffByStoresQuery : IRequest<ApiResponse<PagedResult<StaffUserResponseDto>>>
{
    public List<Guid> StoreIds { get; }
    public string? Role { get; }
    public PaginationRequest? Request { get; }

    public GetStaffByStoresQuery(List<Guid> storeIds, string? role = null, PaginationRequest? request = null)
    {
        StoreIds = storeIds;
        Role = role;
        Request = request;
    }
}

public class GetStaffByStoresQueryHandler
    : IRequestHandler<GetStaffByStoresQuery, ApiResponse<PagedResult<StaffUserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly ILogger<GetStaffByStoresQueryHandler> _logger;

    public GetStaffByStoresQueryHandler(
        IUnitOfWork unitOfWork,
        IProfileServiceClient profileServiceClient,
        ILogger<GetStaffByStoresQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _profileServiceClient = profileServiceClient;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<StaffUserResponseDto>>> Handle(GetStaffByStoresQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var staffProfiles = await _profileServiceClient.GetStaffProfilesByStoreIdsAsync(
            request.StoreIds,
            cancellationToken);
        var staffProfileMap = staffProfiles.ToDictionary(x => x.UserId);
        var staffUsers = await _unitOfWork.Auth.GetUsersByIdsAsync(
            staffProfileMap.Keys.ToArray(),
            request.Role);

        _logger.LogInformation(
            "GetStaffByStores: matchedUsers={MatchedUsers}, requestedStoreIds={StoreIds}, requestedRole={Role}",
            staffUsers.Count,
            string.Join(",", request.StoreIds),
            request.Role ?? "ALL");

        var projected = staffUsers
            .OrderByDescending(u => u.CreatedAt)
            .Select(u =>
            {
                staffProfileMap.TryGetValue(u.Id, out var profile);

                return new StaffUserResponseDto
                {
                    UserId = u.Id,
                    Username = u.Username,
                    FullName = string.IsNullOrWhiteSpace(profile?.FullName) ? u.Username : profile.FullName,
                    Email = u.Email,
                    Status = u.Status.ToString(),
                    StoreId = profile?.StoreId ?? Guid.Empty,
                    FranchiseeId = profile?.FranchiseeId,
                    Position = profile?.Position ?? string.Empty,
                    Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
                    CreatedAt = u.CreatedAt
                };
            });

        var paged = projected.ToPagedResult(pagination.Page, pagination.PageSize);
        return ApiResponse<PagedResult<StaffUserResponseDto>>.Success(paged);
    }
}
