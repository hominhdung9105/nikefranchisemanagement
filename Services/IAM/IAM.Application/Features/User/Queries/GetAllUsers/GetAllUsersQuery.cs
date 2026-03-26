using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace IAM.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<ApiResponse<PagedResult<UserResponseDto>>>
{
    public int Page { get; }
    public int PageSize { get; }

    public GetAllUsersQuery(int page = 1, int pageSize = 20)
    {
        Page = page;
        PageSize = pageSize;
    }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ApiResponse<PagedResult<UserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<UserResponseDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Auth.GetAllUsersAsync();

        var projected = users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Status = u.Status.ToString(),
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
            });

        var paged = projected.ToPagedResult(request.Page, request.PageSize);
        return ApiResponse<PagedResult<UserResponseDto>>.Success(paged);
    }
}
