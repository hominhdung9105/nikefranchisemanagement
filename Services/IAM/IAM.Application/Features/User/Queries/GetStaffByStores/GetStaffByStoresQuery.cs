using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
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
    public GetStaffByStoresQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<StaffUserResponseDto>>> Handle(GetStaffByStoresQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Auth.GetAllUsersAsync();

        var staffUsers = users
            .Where(u => u.StaffProfile != null && request.StoreIds.Contains(u.StaffProfile.StoreId))
            .ToList();

        if (!string.IsNullOrWhiteSpace(request.Role))
            staffUsers = staffUsers
                .Where(u => u.UserRoles.Any(ur => ur.Role.Name.Equals(request.Role, StringComparison.OrdinalIgnoreCase)))
                .ToList();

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

        return ApiResponse<IReadOnlyList<StaffUserResponseDto>>.Success(result);
    }
}
