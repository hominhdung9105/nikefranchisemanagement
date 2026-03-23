using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Common;
using Shared.Common.Exceptions;
using DomainUser = IAM.Domain.Entities.User;

namespace IAM.Application.Features.User.Commands.CreateStaff;

public class CreateStaffCommand : IRequest<ApiResponse<UserResponseDto>>
{
    public CreateStaffRequestDto Dto { get; }
    public CreateStaffCommand(CreateStaffRequestDto dto) => Dto = dto;
}

public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, ApiResponse<UserResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateStaffCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<UserResponseDto>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (await _unitOfWork.Auth.IsHaveUserByUsername(dto.Username))
            throw new ApiException(ResponseError.UserAlreadyExists);

        if (await _unitOfWork.Auth.GetUserByEmail(dto.Email) != null)
            throw new ApiException(ResponseError.UserAlreadyExists);

        var hasher   = new PasswordHasher<DomainUser>();
        var tempUser = new DomainUser { Id = Guid.NewGuid(), Username = dto.Username, Email = dto.Email };

        var newUser = new DomainUser
        {
            Id           = Guid.NewGuid(),
            Username     = dto.Username,
            Email        = dto.Email,
            PasswordHash = hasher.HashPassword(tempUser, dto.Password),
            Status       = UserStatus.Active,
            CreatedAt    = DateTime.UtcNow,
            StaffProfile = new StaffProfile
            {
                StoreId    = (dto.StoreId.HasValue && dto.StoreId.Value != Guid.Empty)
                             ? dto.StoreId.Value
                             : throw new ApiException(ResponseError.StoreIdRequired),
                Position   = Enum.TryParse<StaffPosition>(dto.Position, true, out var pos) ? pos : StaffPosition.Staff,
                AssignedBy = dto.FranchiseeId,
                AssignedAt = DateTime.UtcNow
            }
        };

        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            var role = await _unitOfWork.Roles.GetRoleByNameAsync(dto.Role.Trim());
            if (role != null)
                newUser.UserRoles.Add(new UserRole { UserId = newUser.Id, RoleId = role.Id });
        }

        await _unitOfWork.Auth.AddUser(newUser);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<UserResponseDto>.Success(new UserResponseDto
        {
            Id        = newUser.Id,
            Username  = newUser.Username,
            Email     = newUser.Email,
            Status    = newUser.Status.ToString(),
            CreatedAt = newUser.CreatedAt,
            Roles     = newUser.UserRoles.Select(ur => ur.Role?.Name ?? string.Empty).ToList()
        });
    }
}
