using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Common;

namespace IAM.Application.Features.User.Queries.GetStaffByStores;

public class GetStaffByStoresQuery : IRequest<ApiResponse<IReadOnlyList<StaffUserResponseDto>>>
{
    public List<Guid> StoreIds { get; }
    public string? Role { get; }

    public GetStaffByStoresQuery(List<Guid> storeIds, string? role = null)
    {
        StoreIds = storeIds;
        Role     = role;
    }
}

public class GetStaffByStoresQueryHandler : IRequestHandler<GetStaffByStoresQuery, ApiResponse<IReadOnlyList<StaffUserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetStaffByStoresQueryHandler> _logger;

    public GetStaffByStoresQueryHandler(
        IUnitOfWork unitOfWork,
        ILogger<GetStaffByStoresQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<IReadOnlyList<StaffUserResponseDto>>> Handle(GetStaffByStoresQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Auth.GetAllUsersAsync();
        var usersWithStaffProfile = users.Count(u => u.StaffProfile != null);

        var staffUsers = users
            .Where(u => u.StaffProfile != null && request.StoreIds.Contains(u.StaffProfile.StoreId))
            .ToList();

        _logger.LogInformation(
            "GetStaffByStores: totalUsers={TotalUsers}, usersWithStaffProfile={UsersWithStaffProfile}, matchedUsers={MatchedUsers}, requestedStoreIds={StoreIds}, requestedRole={Role}",
            users.Count,
            usersWithStaffProfile,
            staffUsers.Count,
            string.Join(",", request.StoreIds),
            request.Role ?? "ALL");

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            staffUsers = staffUsers
                .Where(u => u.UserRoles.Any(ur => ur.Role.Name.Equals(request.Role, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            _logger.LogInformation(
                "GetStaffByStores after role filter: matchedUsers={MatchedUsers}, requestedRole={Role}",
                staffUsers.Count,
                request.Role);
        }

        var result = staffUsers.Select(u => new StaffUserResponseDto
        {
            UserId    = u.Id,
            Username  = u.Username,
            Email     = u.Email,
            Status    = u.Status.ToString(),
            StoreId   = u.StaffProfile!.StoreId,
            Position  = u.StaffProfile.Position.ToString(),
            Roles     = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
            CreatedAt = u.CreatedAt
        }).ToList();

        if (usersWithStaffProfile > 0 && result.Count == 0)
        {
            _logger.LogWarning(
                "GetStaffByStores returned no users although staff profiles exist. Check StaffProfiles.StoreId values for requested stores: {StoreIds}",
                string.Join(",", request.StoreIds));
        }

        return ApiResponse<IReadOnlyList<StaffUserResponseDto>>.Success(result);
    }
}
