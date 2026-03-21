using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.RoleDtos;
using IAM.Domain.Entities;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace IAM.Application.Features.Role.Commands.CreateRole;

public class CreateRoleCommand : IRequest<ApiResponse<RoleResponseDto>>
{
    public CreateRoleRequestDto Dto { get; }
    public CreateRoleCommand(CreateRoleRequestDto dto) => Dto = dto;
}

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, ApiResponse<RoleResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateRoleCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<RoleResponseDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = new IAM.Domain.Entities.Role
        {
            Id          = Guid.NewGuid(),
            Name        = request.Dto.Name,
            Description = request.Dto.Description,
            CreatedAt   = DateTime.UtcNow
        };

        await _unitOfWork.Roles.AddRoleAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<RoleResponseDto>.Success(new RoleResponseDto
        {
            Id          = role.Id,
            Name        = role.Name,
            Description = role.Description
        });
    }
}
