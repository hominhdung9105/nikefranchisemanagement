using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift.Application.Common.Interfaces;
using Shift.Application.Features.Shifts;
using Shift.Domain.Entities;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Shift.API.Controllers.Manager;

[ApiController]
[Route("api/manager/shifts")]
[Authorize(Roles = "Manager")]
public class ManagerShiftsController(
    IShiftRepository shiftRepository,
    IStaffDirectoryService staffDirectoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var shifts = await shiftRepository.GetByStoreAsync(storeId, from, to);
        return Ok(ApiResponse<List<ShiftResponse>>.Success(shifts.Select(x => x.ToResponse()).ToList()));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShiftRequest request, CancellationToken cancellationToken)
    {
        var storeId = User.GetStoreId();
        var userId = User.GetUserId();
        EnsureStoreAndTime(storeId, request.StartAt, request.EndAt);

        var isStaffInStore = await staffDirectoryService.IsStaffInStoreAsync(storeId, request.StaffUserId, cancellationToken);
        if (!isStaffInStore)
            throw new ApiException(ResponseError.StaffNotInStore);

        var hasOverlap = await shiftRepository.HasOverlapAsync(storeId, request.StaffUserId, request.StartAt, request.EndAt);
        if (hasOverlap)
            throw new ApiException(ResponseError.ShiftOverlap);

        var shift = new WorkShift
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            StaffUserId = request.StaffUserId,
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            Note = request.Note?.Trim(),
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        await shiftRepository.AddAsync(shift);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ShiftResponse>.Success(shift.ToResponse(), "Shift created successfully"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateShiftRequest request, CancellationToken cancellationToken)
    {
        var storeId = User.GetStoreId();
        var userId = User.GetUserId();
        EnsureStoreAndTime(storeId, request.StartAt, request.EndAt);

        var shift = await shiftRepository.GetByIdAsync(id);
        if (shift == null)
            throw new ApiException(ResponseError.ShiftNotFound);

        if (shift.StoreId != storeId)
            throw new ApiException(ResponseError.Forbidden);

        var isStaffInStore = await staffDirectoryService.IsStaffInStoreAsync(storeId, request.StaffUserId, cancellationToken);
        if (!isStaffInStore)
            throw new ApiException(ResponseError.StaffNotInStore);

        var hasOverlap = await shiftRepository.HasOverlapAsync(storeId, request.StaffUserId, request.StartAt, request.EndAt, id);
        if (hasOverlap)
            throw new ApiException(ResponseError.ShiftOverlap);

        shift.StaffUserId = request.StaffUserId;
        shift.StartAt = request.StartAt;
        shift.EndAt = request.EndAt;
        shift.Note = request.Note?.Trim();
        shift.UpdatedBy = userId;
        shift.UpdatedAt = DateTime.UtcNow;
        await shiftRepository.UpdateAsync(shift);

        return Ok(ApiResponse<ShiftResponse>.Success(shift.ToResponse(), "Shift updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var shift = await shiftRepository.GetByIdAsync(id);
        if (shift == null)
            throw new ApiException(ResponseError.ShiftNotFound);

        if (shift.StoreId != storeId)
            throw new ApiException(ResponseError.Forbidden);

        await shiftRepository.DeleteAsync(shift);
        return Ok(ApiResponse<bool>.Success(true, "Shift deleted successfully"));
    }

    private static void EnsureStoreAndTime(Guid storeId, DateTime startAt, DateTime endAt)
    {
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (endAt <= startAt)
            throw new ApiException(ResponseError.InvalidShiftTimeRange);
    }
}
