using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.RoleDtos;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace IAM.Application.Features.Role.Queries;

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
            Id = role.Id,
            Name = role.Name,
            Description = role.Description
        });
    }
}

public class GetAllRolesQuery : IRequest<ApiResponse<PagedResult<RoleResponseDto>>>
{
    public PaginationRequest? Request { get; }

    public GetAllRolesQuery(PaginationRequest? request = null) => Request = request;
}

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, ApiResponse<PagedResult<RoleResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllRolesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<RoleResponseDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var roles = await _unitOfWork.Roles.GetAllRolesAsync();

        var projected = roles
            .OrderBy(r => r.Name)
            .Select(r => new RoleResponseDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description
            });

        var paged = projected.ToPagedResult(pagination.Page, pagination.PageSize);
        return ApiResponse<PagedResult<RoleResponseDto>>.Success(paged);
    }
}
