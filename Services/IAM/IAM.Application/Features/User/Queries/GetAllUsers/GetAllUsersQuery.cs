using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using MediatR;
using Shared.Common;

namespace IAM.Application.Features.User.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<ApiResponse<IReadOnlyList<UserResponseDto>>> { }

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ApiResponse<IReadOnlyList<UserResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<UserResponseDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Auth.GetAllUsersAsync();
        var result = users.Select(u => new UserResponseDto
        {
            Id        = u.Id,
            Username  = u.Username,
            Email     = u.Email,
            Status    = u.Status.ToString(),
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt,
            Roles     = u.UserRoles.Select(ur => ur.Role.Name).ToList()
        }).ToList();

        return ApiResponse<IReadOnlyList<UserResponseDto>>.Success(result);
    }
}
