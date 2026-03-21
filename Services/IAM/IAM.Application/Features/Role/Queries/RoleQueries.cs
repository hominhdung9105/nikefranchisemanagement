using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.RoleDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.Role.Queries;

// ── GetRoleById ──────────────────────────────────────────────────────────────

public class GetRoleByIdQuery : IRequest<ApiResponse<RoleResponseDto>>
{
    public Guid Id { get; }
    public GetRoleByIdQuery(Guid id) => Id = id;
}

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, ApiResponse<RoleResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetRoleByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<RoleResponseDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.GetRoleByIdAsync(request.Id)
            ?? throw new ApiException(ResponseError.RoleNotFound);

        return ApiResponse<RoleResponseDto>.Success(new RoleResponseDto
        {
            Id          = role.Id,
            Name        = role.Name,
            Description = role.Description
        });
    }
}

// ── GetAllRoles ───────────────────────────────────────────────────────────────

public class GetAllRolesQuery : IRequest<ApiResponse<IReadOnlyList<RoleResponseDto>>> { }

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, ApiResponse<IReadOnlyList<RoleResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetAllRolesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<RoleResponseDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await _unitOfWork.Roles.GetAllRolesAsync();
        var result = roles.Select(r => new RoleResponseDto
        {
            Id          = r.Id,
            Name        = r.Name,
            Description = r.Description
        }).ToList();

        return ApiResponse<IReadOnlyList<RoleResponseDto>>.Success(result);
    }
}
