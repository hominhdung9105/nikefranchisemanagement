using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Services;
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
    private readonly IProfileServiceClient _profileServiceClient;

    public GetStaffByFranchiseeQueryHandler(IUnitOfWork unitOfWork, IProfileServiceClient profileServiceClient)
    {
        _unitOfWork = unitOfWork;
        _profileServiceClient = profileServiceClient;
    }

    public async Task<ApiResponse<PagedResult<StaffUserResponseDto>>> Handle(GetStaffByFranchiseeQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var staffProfiles = await _profileServiceClient.GetStaffProfilesByFranchiseeAsync(
            request.FranchiseeId,
            cancellationToken);
        var staffProfileMap = staffProfiles.ToDictionary(x => x.UserId);
        var staffUsers = await _unitOfWork.Auth.GetUsersByIdsAsync(
            staffProfileMap.Keys.ToArray(),
            request.Role);

        var projected = staffUsers
            .OrderByDescending(u => u.CreatedAt)
            .Select(u =>
            {
                staffProfileMap.TryGetValue(u.Id, out var profile);

                return new StaffUserResponseDto
                {
                    UserId = u.Id,
                    Username = u.Username,
                    FullName = string.IsNullOrWhiteSpace(profile?.FullName) ? u.Username : profile.FullName,
                    Email = u.Email,
                    Status = u.Status.ToString(),
                    StoreId = profile?.StoreId ?? Guid.Empty,
                    FranchiseeId = profile?.FranchiseeId,
                    Position = profile?.Position ?? string.Empty,
                    Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
                    CreatedAt = u.CreatedAt
                };
            });

        var paged = projected.ToPagedResult(pagination.Page, pagination.PageSize);
        return ApiResponse<PagedResult<StaffUserResponseDto>>.Success(paged);
    }
}
