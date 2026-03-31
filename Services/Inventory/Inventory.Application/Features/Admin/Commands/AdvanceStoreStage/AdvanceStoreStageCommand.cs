using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Admin.Commands.AdvanceStoreStage;

public record AdvanceStoreStageRequest(Guid? ChangedBy, string? Note);

public record AdvanceStoreStageCommand(Guid StoreId, Guid ChangedBy, string? Note)
    : IRequest<ApiResponse<string>>;

public class AdvanceStoreStageCommandHandler : IRequestHandler<AdvanceStoreStageCommand, ApiResponse<string>>
{
    private static readonly Dictionary<StoreStatus, StoreStatus> NextTransitions = new()
    {
        [StoreStatus.Construction] = StoreStatus.Finishing,
        [StoreStatus.Finishing] = StoreStatus.Inspection,
        [StoreStatus.Inspection] = StoreStatus.Operational
    };

    private readonly IStoreRepository _storeRepo;
    private readonly IStoreStatusHistoryRepository _historyRepo;
    private readonly IUnitOfWork _unitOfWork;

    public AdvanceStoreStageCommandHandler(
        IStoreRepository storeRepo,
        IStoreStatusHistoryRepository historyRepo,
        IUnitOfWork unitOfWork)
    {
        _storeRepo = storeRepo;
        _historyRepo = historyRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<string>> Handle(AdvanceStoreStageCommand command, CancellationToken cancellationToken)
    {
        var store = await _storeRepo.GetByIdAsync(command.StoreId)
            ?? throw new ApiException(ResponseError.StoreNotFound);

        if (!NextTransitions.TryGetValue(store.Status, out var nextStatus))
            throw new ApiException(ResponseError.InvalidStoreStatusTransition);

        var fromStatus = store.Status;
        store.Status = nextStatus;
        store.StatusUpdatedBy = command.ChangedBy;
        store.StatusUpdatedAt = DateTime.UtcNow;
        store.UpdatedAt = DateTime.UtcNow;

        await _storeRepo.UpdateAsync(store);

        await _historyRepo.AddAsync(new StoreStatusHistory
        {
            Id = Guid.NewGuid(),
            StoreId = store.Id,
            FromStatus = fromStatus,
            ToStatus = nextStatus,
            Note = command.Note,
            ChangedBy = command.ChangedBy,
            ChangedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Success(
            $"Store status updated: {fromStatus} -> {nextStatus}",
            "Status advanced successfully");
    }
}

