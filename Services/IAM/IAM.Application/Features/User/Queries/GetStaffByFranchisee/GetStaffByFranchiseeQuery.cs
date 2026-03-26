using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace IAM.Application.Features.User.Queries.GetStaffByFranchisee;

public class GetStaffByFranchiseeQuery : IRequest<ApiResponse<PagedResult<StaffUserResponseDto>>>
{
    public Guid FranchiseeId { get; }
    public string? Role { get; }
    public PaginationRequest? Request { get; }

    public GetStaffByFranchiseeQuery(Guid franchiseeId, string? role = null, PaginationRequest? request = null)
    {
        FranchiseeId = franchiseeId;
        Role = role;
        Request = request;
    }
}

public class GetStaffByFranchiseeQueryHandler
    : IRequestHandler<GetStaffByFranchiseeQuery, ApiResponse<PagedResult<StaffUserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStaffByFranchiseeQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<StaffUserResponseDto>>> Handle(GetStaffByFranchiseeQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var staffUsers = await _unitOfWork.Auth.GetStaffByFranchiseeAsync(request.FranchiseeId, request.Role);

        var projected = staffUsers
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new StaffUserResponseDto
            {
                UserId = u.Id,
                Username = u.Username,
                FullName = string.IsNullOrWhiteSpace(u.StaffProfile?.FullName) ? u.Username : u.StaffProfile.FullName,
                Email = u.Email,
                Status = u.Status.ToString(),
                StoreId = u.StaffProfile!.StoreId,
                FranchiseeId = u.StaffProfile.AssignedBy,
                Position = u.StaffProfile.Position.ToString(),
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
                CreatedAt = u.CreatedAt
            });

        var paged = projected.ToPagedResult(pagination.Page, pagination.PageSize);
        return ApiResponse<PagedResult<StaffUserResponseDto>>.Success(paged);
    }
}
