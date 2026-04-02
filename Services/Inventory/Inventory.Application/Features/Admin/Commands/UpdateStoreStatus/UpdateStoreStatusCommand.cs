using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Admin.Commands.UpdateStoreStatus;

public record UpdateStoreStatusCommand(Guid StoreId, UpdateStoreStatusRequest Request, Guid AdminUserId)
    : IRequest<ApiResponse<string>>;

public class UpdateStoreStatusCommandHandler : IRequestHandler<UpdateStoreStatusCommand, ApiResponse<string>>
{
    private static readonly Dictionary<StoreStatus, HashSet<StoreStatus>> ValidTransitions = new()
    {
        [StoreStatus.Construction] = new() { StoreStatus.Finishing },
        [StoreStatus.Finishing]    = new() { StoreStatus.Inspection },
        [StoreStatus.Inspection]   = new() { StoreStatus.Operational },
        [StoreStatus.Operational]  = new() { StoreStatus.Suspended, StoreStatus.Closed },
        [StoreStatus.Suspended]    = new() { StoreStatus.Operational },
        [StoreStatus.Closed]       = new()
    };

    private readonly IStoreRepository _storeRepo;
    private readonly IStoreStatusHistoryRepository _historyRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStoreStatusCommandHandler(
        IStoreRepository storeRepo,
        IStoreStatusHistoryRepository historyRepo,
        IUnitOfWork unitOfWork)
    {
        _storeRepo   = storeRepo;
        _historyRepo = historyRepo;
        _unitOfWork  = unitOfWork;
    }

    public async Task<ApiResponse<string>> Handle(UpdateStoreStatusCommand command, CancellationToken cancellationToken)
    {
        var store = await _storeRepo.GetByIdAsync(command.StoreId)
            ?? throw new ApiException(ResponseError.StoreNotFound);

        if (!ValidTransitions.TryGetValue(store.Status, out var allowed)
            || !allowed.Contains(command.Request.ToStatus))
        {
            throw new ApiException(ResponseError.InvalidStoreStatusTransition);
        }

        var fromStatus = store.Status;
        store.Status          = command.Request.ToStatus;
        store.StatusUpdatedBy = command.AdminUserId;
        store.StatusUpdatedAt = DateTime.UtcNow;
        store.UpdatedAt       = DateTime.UtcNow;

        await _storeRepo.UpdateAsync(store);

        await _historyRepo.AddAsync(new StoreStatusHistory
        {
            Id         = Guid.NewGuid(),
            StoreId    = command.StoreId,
            FromStatus = fromStatus,
            ToStatus   = command.Request.ToStatus,
            Note       = command.Request.Note,
            ChangedBy  = command.AdminUserId,
            ChangedAt  = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success(
            $"Store status updated: {fromStatus} → {command.Request.ToStatus}",
            "Status updated successfully");
    }
}
