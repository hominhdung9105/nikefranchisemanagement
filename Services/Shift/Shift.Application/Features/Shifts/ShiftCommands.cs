using MediatR;
using Shift.Application.Common.Interfaces;
using Shift.Domain.Entities;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Shift.Application.Features.Shifts;

public record CreateShiftCommand(
    Guid StoreId,
    Guid CreatedBy,
    CreateShiftRequest Request) : IRequest<ApiResponse<ShiftResponse>>;

public class CreateShiftCommandHandler : IRequestHandler<CreateShiftCommand, ApiResponse<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IStaffDirectoryService _staffDirectoryService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateShiftCommandHandler(
        IShiftRepository shiftRepository,
        IStaffDirectoryService staffDirectoryService,
        IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _staffDirectoryService = staffDirectoryService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ShiftResponse>> Handle(CreateShiftCommand command, CancellationToken cancellationToken)
    {
        var normalizedStartAt = ShiftTimeNormalization.NormalizeIncoming(command.Request.StartAt);
        var normalizedEndAt = ShiftTimeNormalization.NormalizeIncoming(command.Request.EndAt);

        ShiftCommandGuard.EnsureStoreAndTime(command.StoreId, normalizedStartAt, normalizedEndAt);

        var isStaffInStore = await _staffDirectoryService.IsStaffInStoreAsync(
            command.StoreId,
            command.Request.StaffUserId,
            cancellationToken);
        if (!isStaffInStore)
            throw new ApiException(ResponseError.StaffNotInStore);

        var hasOverlap = await _shiftRepository.HasOverlapAsync(
            command.StoreId,
            command.Request.StaffUserId,
            normalizedStartAt,
            normalizedEndAt);
        if (hasOverlap)
            throw new ApiException(ResponseError.ShiftOverlap);

        var shift = new WorkShift
        {
            Id = Guid.NewGuid(),
            StoreId = command.StoreId,
            StaffUserId = command.Request.StaffUserId,
            StartAt = normalizedStartAt,
            EndAt = normalizedEndAt,
            Note = command.Request.Note?.Trim(),
            CreatedBy = command.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        await _shiftRepository.AddAsync(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ShiftResponse>.Success(shift.ToResponse(), "Shift created successfully");
    }
}

public record UpdateShiftCommand(
    Guid ShiftId,
    Guid StoreId,
    Guid UpdatedBy,
    UpdateShiftRequest Request) : IRequest<ApiResponse<ShiftResponse>>;

public class UpdateShiftCommandHandler : IRequestHandler<UpdateShiftCommand, ApiResponse<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IStaffDirectoryService _staffDirectoryService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateShiftCommandHandler(
        IShiftRepository shiftRepository,
        IStaffDirectoryService staffDirectoryService,
        IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _staffDirectoryService = staffDirectoryService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ShiftResponse>> Handle(UpdateShiftCommand command, CancellationToken cancellationToken)
    {
        var normalizedStartAt = ShiftTimeNormalization.NormalizeIncoming(command.Request.StartAt);
        var normalizedEndAt = ShiftTimeNormalization.NormalizeIncoming(command.Request.EndAt);

        ShiftCommandGuard.EnsureStoreAndTime(command.StoreId, normalizedStartAt, normalizedEndAt);

        var shift = await _shiftRepository.GetByIdAsync(command.ShiftId);
        if (shift == null)
            throw new ApiException(ResponseError.ShiftNotFound);

        if (shift.StoreId != command.StoreId)
            throw new ApiException(ResponseError.Forbidden);

        var isStaffInStore = await _staffDirectoryService.IsStaffInStoreAsync(
            command.StoreId,
            command.Request.StaffUserId,
            cancellationToken);
        if (!isStaffInStore)
            throw new ApiException(ResponseError.StaffNotInStore);

        var hasOverlap = await _shiftRepository.HasOverlapAsync(
            command.StoreId,
            command.Request.StaffUserId,
            normalizedStartAt,
            normalizedEndAt,
            command.ShiftId);
        if (hasOverlap)
            throw new ApiException(ResponseError.ShiftOverlap);

        shift.StaffUserId = command.Request.StaffUserId;
        shift.StartAt = normalizedStartAt;
        shift.EndAt = normalizedEndAt;
        shift.Note = command.Request.Note?.Trim();
        shift.UpdatedBy = command.UpdatedBy;
        shift.UpdatedAt = DateTime.UtcNow;

        await _shiftRepository.UpdateAsync(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ShiftResponse>.Success(shift.ToResponse(), "Shift updated successfully");
    }
}

public record DeleteShiftCommand(Guid ShiftId, Guid StoreId) : IRequest<ApiResponse<bool>>;

public class DeleteShiftCommandHandler : IRequestHandler<DeleteShiftCommand, ApiResponse<bool>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteShiftCommand command, CancellationToken cancellationToken)
    {
        if (command.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var shift = await _shiftRepository.GetByIdAsync(command.ShiftId);
        if (shift == null)
            throw new ApiException(ResponseError.ShiftNotFound);

        if (shift.StoreId != command.StoreId)
            throw new ApiException(ResponseError.Forbidden);

        await _shiftRepository.DeleteAsync(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true, "Shift deleted successfully");
    }
}

internal static class ShiftCommandGuard
{
    public static void EnsureStoreAndTime(Guid storeId, DateTime startAt, DateTime endAt)
    {
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (endAt <= startAt)
            throw new ApiException(ResponseError.InvalidShiftTimeRange);
    }
}

internal static class ShiftTimeNormalization
{
    private static readonly TimeZoneInfo BusinessTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
        OperatingSystem.IsWindows() ? "SE Asia Standard Time" : "Asia/Ho_Chi_Minh");

    public static DateTime NormalizeIncoming(DateTime value)
    {
        if (value.Kind == DateTimeKind.Utc)
        {
            return DateTime.SpecifyKind(
                TimeZoneInfo.ConvertTimeFromUtc(value, BusinessTimeZone),
                DateTimeKind.Unspecified);
        }

        if (value.Kind == DateTimeKind.Local)
        {
            return DateTime.SpecifyKind(
                TimeZoneInfo.ConvertTime(value, BusinessTimeZone),
                DateTimeKind.Unspecified);
        }

        return value;
    }
}
