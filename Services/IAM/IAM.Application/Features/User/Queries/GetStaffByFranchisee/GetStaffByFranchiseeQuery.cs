using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Shared.Common;

namespace IAM.Application.Features.User.Queries.GetStaffByFranchisee;

public class GetStaffByFranchiseeQuery : IRequest<ApiResponse<IReadOnlyList<StaffUserResponseDto>>>
{
    public Guid FranchiseeId { get; }
    public string? Role { get; }

    public GetStaffByFranchiseeQuery(Guid franchiseeId, string? role = null)
    {
        FranchiseeId = franchiseeId;
        Role         = role;
    }
}

public class GetStaffByFranchiseeQueryHandler : IRequestHandler<GetStaffByFranchiseeQuery, ApiResponse<IReadOnlyList<StaffUserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetStaffByFranchiseeQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<StaffUserResponseDto>>> Handle(GetStaffByFranchiseeQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Auth.GetAllUsersAsync();

        var staffUsers = users
            .Where(u => u.StaffProfile != null && u.StaffProfile.AssignedBy == request.FranchiseeId)
            .ToList();

        if (!string.IsNullOrWhiteSpace(request.Role))
            staffUsers = staffUsers
                .Where(u => u.UserRoles.Any(ur => ur.Role.Name.Equals(request.Role, StringComparison.OrdinalIgnoreCase)))
                .ToList();

        var result = staffUsers.Select(u => new StaffUserResponseDto
        {
            UserId       = u.Id,
            Username     = u.Username,
            Email        = u.Email,
            Status       = u.Status.ToString(),
            StoreId      = u.StaffProfile!.StoreId,
            FranchiseeId = u.StaffProfile.AssignedBy,
            Position     = u.StaffProfile.Position.ToString(),
            Roles        = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
            CreatedAt    = u.CreatedAt
        }).ToList();

        return ApiResponse<IReadOnlyList<StaffUserResponseDto>>.Success(result);
    }
}
