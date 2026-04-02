using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Franchisee.Commands;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Manager.Commands;

public record CreateManagerPurchaseOrderCommand(Guid StoreId, CreatePurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto>;

public class CreateManagerPurchaseOrderCommandHandler
    : IRequestHandler<CreateManagerPurchaseOrderCommand, PurchaseOrderDto>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;
    private readonly IProductCatalogService _productCatalogService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateManagerPurchaseOrderCommandHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService,
        IProductCatalogService productCatalogService,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
        _productCatalogService = productCatalogService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto> Handle(CreateManagerPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ArgumentException("StoreId is required.");

        if (request.Request.Items == null || request.Request.Items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        if (request.Request.Items.Any(item => item.RequestedQuantity <= 0))
            throw new ArgumentException("Requested quantity must be greater than 0.");

        var store = await _inventoryIntegrationService.GetStoreByIdAsync(request.StoreId, cancellationToken);
        if (store == null)
            throw new InvalidOperationException("Cannot resolve store information for this manager.");

        var itemSnapshots = await PurchaseOrderCommandRules.BuildItemSnapshotsAsync(
            request.Request.Items,
            _productCatalogService,
            allowZeroQuantity: false,
            cancellationToken);

        var purchaseOrder = PurchaseOrderMappings.CreatePendingFranchiseeApprovalOrder(
            request.Request.Note,
            itemSnapshots,
            store.FranchiseeId,
            request.StoreId);

        await _repository.AddAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}
