using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace IAM.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<ApiResponse<PagedResult<UserResponseDto>>>
{
    public PaginationRequest? Request { get; }

    public GetAllUsersQuery(PaginationRequest? request = null) => Request = request;
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ApiResponse<PagedResult<UserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<UserResponseDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var users = await _unitOfWork.Auth.GetAllUsersAsync();

        var projected = users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.SystemProfile != null
                    ? u.SystemProfile.FullName
                    : u.StaffProfile != null
                        ? u.StaffProfile.FullName
                        : u.FranchiseeProfile != null
                            ? u.FranchiseeProfile.FullName
                            : null,
                PreferredRegion = u.SystemProfile != null ? u.SystemProfile.PreferredRegion : null,
                Status = u.Status.ToString(),
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
            });

        var paged = projected.ToPagedResult(pagination.Page, pagination.PageSize);
        return ApiResponse<PagedResult<UserResponseDto>>.Success(paged);
    }
}
