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
        _logger     = logger;
    }

    public async Task<ApiResponse<IReadOnlyList<StaffUserResponseDto>>> Handle(GetStaffByStoresQuery request, CancellationToken cancellationToken)
    {
        // Query filtered directly at DB level — no full-table scan
        var staffUsers = await _unitOfWork.Auth.GetStaffByStoreIdsAsync(request.StoreIds, request.Role);

        _logger.LogInformation(
            "GetStaffByStores: matchedUsers={MatchedUsers}, requestedStoreIds={StoreIds}, requestedRole={Role}",
            staffUsers.Count,
            string.Join(",", request.StoreIds),
            request.Role ?? "ALL");

        var result = staffUsers.Select(u => new StaffUserResponseDto
        {
            UserId    = u.Id,
            Username  = u.Username,
            FullName  = string.IsNullOrWhiteSpace(u.StaffProfile?.FullName) ? u.Username : u.StaffProfile.FullName,
            Email     = u.Email,
            Status    = u.Status.ToString(),
            StoreId   = u.StaffProfile!.StoreId,
            Position  = u.StaffProfile.Position.ToString(),
            Roles     = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
            CreatedAt = u.CreatedAt
        }).ToList();

        return ApiResponse<IReadOnlyList<StaffUserResponseDto>>.Success(result);
    }
}
