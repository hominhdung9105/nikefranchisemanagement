using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Services;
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
    private readonly IIamEmailService _emailService;
    private readonly IProfileServiceClient _profileServiceClient;

    public CreateStaffCommandHandler(
        IUnitOfWork unitOfWork,
        IIamEmailService emailService,
        IProfileServiceClient profileServiceClient)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _profileServiceClient = profileServiceClient;
    }

    public async Task<ApiResponse<UserResponseDto>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var email = dto.Email.Trim();
        var username = string.IsNullOrWhiteSpace(dto.Username)
            ? await GenerateUniqueUsernameAsync(email)
            : dto.Username.Trim();
        var fullName = string.IsNullOrWhiteSpace(dto.FullName)
            ? username
            : dto.FullName.Trim();
        var password = string.IsNullOrWhiteSpace(dto.Password)
            ? GenerateTemporaryPassword()
            : dto.Password.Trim();

        if (await _unitOfWork.Auth.IsHaveUserByUsername(username))
            throw new ApiException(ResponseError.UserAlreadyExists);

        if (await _unitOfWork.Auth.GetUserBasicByEmailAsync(email) != null)
            throw new ApiException(ResponseError.EmailAlreadyExists);

        var hasher = new PasswordHasher<DomainUser>();
        var tempUser = new DomainUser { Id = Guid.NewGuid(), Username = username, Email = email };

        var newUser = new DomainUser
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = hasher.HashPassword(tempUser, password),
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var storeId = (dto.StoreId.HasValue && dto.StoreId.Value != Guid.Empty)
            ? dto.StoreId.Value
            : throw new ApiException(ResponseError.StoreIdRequired);

        var effectiveRole = string.IsNullOrWhiteSpace(dto.Role)
            ? (dto.Position?.Trim() ?? "Staff")
            : dto.Role.Trim();
        if (!string.IsNullOrWhiteSpace(effectiveRole))
        {
            var role = await _unitOfWork.Roles.GetRoleByNameAsync(effectiveRole);
            if (role != null)
                newUser.UserRoles.Add(new UserRole { UserId = newUser.Id, RoleId = role.Id });
        }

        await _unitOfWork.Auth.AddUser(newUser);
        await _unitOfWork.SaveChangesAsync();

        var staffProfileSynced = await _profileServiceClient.UpsertStaffProfileAsync(
            newUser.Id,
            storeId,
            dto.FranchiseeId,
            fullName,
            dto.Position?.Trim() ?? "Staff",
            cancellationToken);
        if (!staffProfileSynced)
            throw new InvalidOperationException($"Failed to create staff profile for UserId={newUser.Id}.");

        await _emailService.PublishStaffWelcomeEmailAsync(email, fullName, username, password, effectiveRole);

        return ApiResponse<UserResponseDto>.Success(new UserResponseDto
        {
            Id = newUser.Id,
            Username = newUser.Username,
            Email = newUser.Email,
            FullName = fullName,
            Status = newUser.Status.ToString(),
            CreatedAt = newUser.CreatedAt,
            Roles = newUser.UserRoles.Select(ur => ur.Role?.Name ?? string.Empty).ToList()
        });
    }

    private async Task<string> GenerateUniqueUsernameAsync(string email)
    {
        var baseUsername = email.Split('@')[0].Trim().ToLowerInvariant();
        baseUsername = new string(baseUsername
            .Select(ch => char.IsLetterOrDigit(ch) || ch is '.' or '_' ? ch : '.')
            .ToArray())
            .Trim('.');

        if (string.IsNullOrWhiteSpace(baseUsername))
        {
            baseUsername = "staff";
        }

        var candidate = baseUsername;
        var suffix = 1;

        while (await _unitOfWork.Auth.IsHaveUserByUsername(candidate))
        {
            candidate = $"{baseUsername}{suffix++}";
        }

        return candidate;
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        return new string(
            Enumerable.Repeat(chars, 12)
                .Select(s => s[Random.Shared.Next(s.Length)])
                .ToArray());
    }
}


