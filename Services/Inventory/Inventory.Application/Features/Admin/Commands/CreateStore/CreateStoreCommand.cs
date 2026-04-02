using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Admin.Commands.CreateStore;

public record CreateStoreCommand(Guid AdminUserId, CreateStoreRequest Request)
    : IRequest<ApiResponse<StoreResponse>>;

public class CreateStoreCommandHandler : IRequestHandler<CreateStoreCommand, ApiResponse<StoreResponse>>
{
    private readonly IStoreRepository _storeRepo;
    private readonly IStoreStatusHistoryRepository _historyRepo;
    private readonly IStoreProvisioningService _storeProvisioningService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateStoreCommandHandler(
        IStoreRepository storeRepo,
        IStoreStatusHistoryRepository historyRepo,
        IStoreProvisioningService storeProvisioningService,
        IUnitOfWork unitOfWork)
    {
        _storeRepo   = storeRepo;
        _historyRepo = historyRepo;
        _storeProvisioningService = storeProvisioningService;
        _unitOfWork  = unitOfWork;
    }

    public async Task<ApiResponse<StoreResponse>> Handle(CreateStoreCommand command, CancellationToken cancellationToken)
    {
        if (await _storeRepo.ExistsByContractIdAsync(command.Request.ContractId))
            throw new ApiException(ResponseError.ContractAlreadyHasStore);

        var store = new Store
        {
            Id              = Guid.NewGuid(),
            FranchiseeId    = command.Request.FranchiseeId,
            ContractId      = command.Request.ContractId,
            Name            = command.Request.Name,
            AddressLine     = command.Request.AddressLine,
            City            = command.Request.City,
            Region          = command.Request.Region,
            Area            = command.Request.Area,
            Phone           = command.Request.Phone,
            Email           = command.Request.Email,
            Status          = StoreStatus.Construction,
            StatusUpdatedBy = command.AdminUserId,
            StatusUpdatedAt = DateTime.UtcNow,
            CreatedAt       = DateTime.UtcNow
        };

        await _storeRepo.AddAsync(store);

        await _historyRepo.AddAsync(new StoreStatusHistory
        {
            Id         = Guid.NewGuid(),
            StoreId    = store.Id,
            FromStatus = null,
            ToStatus   = StoreStatus.Construction,
            Note       = "Store created",
            ChangedBy  = command.AdminUserId,
            ChangedAt  = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();
        await _storeProvisioningService.EnsureNewStoreProvisionedAsync(store.Id, cancellationToken);

        return ApiResponse<StoreResponse>.Success(store.ToResponse(), "Store created successfully");
    }
}
