using MediatR;
using Shift.Application.Common.Interfaces;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Shift.Application.Features.Shifts;

public record GetStoreShiftsQuery(Guid StoreId, DateTime? From, DateTime? To) : IRequest<ApiResponse<List<ShiftResponse>>>;

public class GetStoreShiftsQueryHandler : IRequestHandler<GetStoreShiftsQuery, ApiResponse<List<ShiftResponse>>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetStoreShiftsQueryHandler(IShiftRepository shiftRepository) => _shiftRepository = shiftRepository;

    public async Task<ApiResponse<List<ShiftResponse>>> Handle(GetStoreShiftsQuery request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var normalizedFrom = request.From.HasValue
            ? ShiftTimeNormalization.NormalizeIncoming(request.From.Value)
            : (DateTime?)null;
        var normalizedTo = request.To.HasValue
            ? ShiftTimeNormalization.NormalizeIncoming(request.To.Value)
            : (DateTime?)null;

        var shifts = await _shiftRepository.GetByStoreAsync(request.StoreId, normalizedFrom, normalizedTo);
        return ApiResponse<List<ShiftResponse>>.Success(shifts.Select(x => x.ToResponse()).ToList());
    }
}

public record GetStaffShiftsQuery(Guid StoreId, Guid StaffUserId, DateTime? From, DateTime? To)
    : IRequest<ApiResponse<List<ShiftResponse>>>;

public class GetStaffShiftsQueryHandler : IRequestHandler<GetStaffShiftsQuery, ApiResponse<List<ShiftResponse>>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetStaffShiftsQueryHandler(IShiftRepository shiftRepository) => _shiftRepository = shiftRepository;

    public async Task<ApiResponse<List<ShiftResponse>>> Handle(GetStaffShiftsQuery request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (request.StaffUserId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        var normalizedFrom = request.From.HasValue
            ? ShiftTimeNormalization.NormalizeIncoming(request.From.Value)
            : (DateTime?)null;
        var normalizedTo = request.To.HasValue
            ? ShiftTimeNormalization.NormalizeIncoming(request.To.Value)
            : (DateTime?)null;

        var shifts = await _shiftRepository.GetByStaffAsync(request.StoreId, request.StaffUserId, normalizedFrom, normalizedTo);
        return ApiResponse<List<ShiftResponse>>.Success(shifts.Select(x => x.ToResponse()).ToList());
    }
}
