using MediatR;
using Profile.Application.Common.Interfaces.Repositories;
using Profile.Application.Features.Common.Dtos;
using Profile.Domain.Entities;
using Profile.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Profile.Application.Features.Profile;

public record CreateStaffProfileCommand(StaffProfileCreateRequestDto Request) : IRequest<ApiResponse<bool>>;
public record UpdateStaffProfileCommand(Guid UserId, StaffProfileUpdateRequestDto Request) : IRequest<ApiResponse<bool>>;
public record UpsertFranchiseeProfileCommand(FranchiseeProfileUpsertRequestDto Request) : IRequest<ApiResponse<bool>>;
public record LinkFranchiseeStoreCommand(Guid FranchiseeId, FranchiseeStoreLinkRequestDto Request) : IRequest<ApiResponse<bool>>;
public record GetProfileSummariesByUserIdsQuery(List<Guid> UserIds) : IRequest<ApiResponse<List<ProfileSummaryDto>>>;
public record GetStaffByStoreIdsQuery(List<Guid> StoreIds) : IRequest<ApiResponse<List<StaffProfileResponseDto>>>;
public record GetStaffByFranchiseeQuery(Guid FranchiseeId) : IRequest<ApiResponse<List<StaffProfileResponseDto>>>;
public record CheckStoreMembershipQuery(Guid UserId, Guid StoreId) : IRequest<ApiResponse<StoreMembershipCheckResponseDto>>;
public record GetActiveInspectorProfilesByRegionQuery(string Region) : IRequest<ApiResponse<List<InspectorProfileResponseDto>>>;
public record GetConsultantProfileQuery(Guid ConsultantId) : IRequest<ApiResponse<ConsultantProfileResponseDto?>>;
public record GetActiveConsultantProfilesByRegionQuery(string Region) : IRequest<ApiResponse<List<ConsultantProfileResponseDto>>>;

public class CreateStaffProfileCommandHandler : IRequestHandler<CreateStaffProfileCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStaffProfileCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<bool>> Handle(CreateStaffProfileCommand request, CancellationToken cancellationToken)
    {
        if (request.Request.UserId == Guid.Empty)
            throw new ApiException(ResponseError.UserNotFound);

        if (request.Request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var existing = await _unitOfWork.StaffProfiles.GetByUserIdAsync(request.Request.UserId, cancellationToken);
        if (existing != null)
        {
            existing.StoreId = request.Request.StoreId;
            existing.FranchiseeId = request.Request.FranchiseeId;
            existing.FullName = string.IsNullOrWhiteSpace(request.Request.FullName)
                ? existing.FullName
                : request.Request.FullName.Trim();
            existing.Position = Enum.TryParse<StaffPosition>(request.Request.Position, true, out var parsedExisting)
                ? parsedExisting
                : StaffPosition.Staff;
            existing.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<bool>.Success(true);
        }

        await _unitOfWork.StaffProfiles.AddAsync(new StaffProfile
        {
            UserId = request.Request.UserId,
            StoreId = request.Request.StoreId,
            FranchiseeId = request.Request.FranchiseeId,
            FullName = string.IsNullOrWhiteSpace(request.Request.FullName)
                ? "Staff"
                : request.Request.FullName.Trim(),
            Position = Enum.TryParse<StaffPosition>(request.Request.Position, true, out var parsedNew)
                ? parsedNew
                : StaffPosition.Staff,
            AssignedAt = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Success(true);
    }
}

public class UpdateStaffProfileCommandHandler : IRequestHandler<UpdateStaffProfileCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStaffProfileCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<bool>> Handle(UpdateStaffProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await _unitOfWork.StaffProfiles.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new ApiException(ResponseError.UserNotFranchiseeStaff);

        if (!string.IsNullOrWhiteSpace(request.Request.FullName))
        {
            profile.FullName = request.Request.FullName.Trim();
        }

        if (request.Request.StoreId.HasValue && request.Request.StoreId.Value != Guid.Empty)
        {
            profile.StoreId = request.Request.StoreId.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Request.Position)
            && Enum.TryParse<StaffPosition>(request.Request.Position.Trim(), true, out var position))
        {
            profile.Position = position;
        }

        profile.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}

public class UpsertFranchiseeProfileCommandHandler : IRequestHandler<UpsertFranchiseeProfileCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpsertFranchiseeProfileCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<bool>> Handle(UpsertFranchiseeProfileCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.FranchiseeProfiles
            .GetByFranchiseeIdAsync(request.Request.FranchiseeId, cancellationToken);

        if (existing == null)
        {
            await _unitOfWork.FranchiseeProfiles.AddAsync(new FranchiseeProfile
            {
                UserId = request.Request.UserId,
                FranchiseeId = request.Request.FranchiseeId,
                FullName = request.Request.FullName.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(request.Request.PhoneNumber) ? null : request.Request.PhoneNumber.Trim(),
                NationalId = string.IsNullOrWhiteSpace(request.Request.NationalId) ? null : request.Request.NationalId.Trim(),
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
        }
        else
        {
            if (existing.UserId != request.Request.UserId)
                return ApiResponse<bool>.Success(false, "Franchisee profile is linked to another user.");

            existing.FullName = request.Request.FullName.Trim();
            existing.PhoneNumber = string.IsNullOrWhiteSpace(request.Request.PhoneNumber) ? null : request.Request.PhoneNumber.Trim();
            existing.NationalId = string.IsNullOrWhiteSpace(request.Request.NationalId) ? null : request.Request.NationalId.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Success(true);
    }
}

public class LinkFranchiseeStoreCommandHandler : IRequestHandler<LinkFranchiseeStoreCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public LinkFranchiseeStoreCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<bool>> Handle(LinkFranchiseeStoreCommand request, CancellationToken cancellationToken)
    {
        var profile = await _unitOfWork.FranchiseeProfiles
            .GetByFranchiseeIdAsync(request.FranchiseeId, cancellationToken);
        if (profile == null)
            return ApiResponse<bool>.Success(false, "Franchisee profile not found.");

        profile.StoreId = request.Request.StoreId;
        profile.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}


