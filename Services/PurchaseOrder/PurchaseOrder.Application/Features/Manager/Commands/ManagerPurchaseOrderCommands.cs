using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;
using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Manager.Commands;

public record CreateManagerPurchaseOrderCommand(Guid FranchiseeId, Guid StoreId, CreatePurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto>;

public class CreateManagerPurchaseOrderCommandHandler
    : IRequestHandler<CreateManagerPurchaseOrderCommand, PurchaseOrderDto>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateManagerPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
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

        var purchaseOrder = PurchaseOrderMappings.CreateSubmittedOrder(
            request.Request,
            request.FranchiseeId,
            request.StoreId);

        await _repository.AddAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

public record DeliverPurchaseOrderCommand(Guid Id, DeliverPurchaseOrderRequest Request, Guid ManagerStoreId) : IRequest<bool>;

public class DeliverPurchaseOrderCommandHandler : IRequestHandler<DeliverPurchaseOrderCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryIntegrationService _inventoryService;

    public DeliverPurchaseOrderCommandHandler(
        IPurchaseOrderRepository repository,
        IUnitOfWork unitOfWork,
        IInventoryIntegrationService inventoryService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _inventoryService = inventoryService;
    }

    public async Task<bool> Handle(DeliverPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return false;

        if (po.StoreId != request.ManagerStoreId)
            throw new UnauthorizedAccessException("You are not authorized to deliver this purchase order.");

        if (po.Status != PurchaseOrderStatus.Shipped)
            throw new InvalidOperationException($"Cannot deliver. Current status is {po.Status}");

        po.Note = string.IsNullOrEmpty(po.Note) ? request.Request.Note : $"{po.Note} | {request.Request.Note}";

        var stockUpdates = new List<StockUpdateItem>();
        foreach (var deliveryItem in request.Request.Items)
        {
            var item = po.Items.FirstOrDefault(i => i.Id == deliveryItem.PurchaseOrderItemId);
            if (item == null)
                throw new ArgumentException($"Item {deliveryItem.PurchaseOrderItemId} not found in this PO.");

            if (item.ApprovedQuantity == null)
                throw new InvalidOperationException($"Item {item.ProductName} was not approved properly.");

            if (deliveryItem.ReceivedQuantity < 0 || deliveryItem.ReceivedQuantity > item.ApprovedQuantity.Value)
                throw new ArgumentException(
                    $"Invalid received quantity for item {item.ProductName}. Cannot exceed {item.ApprovedQuantity.Value}.");

            item.ReceivedQuantity = deliveryItem.ReceivedQuantity;

            if (item.ReceivedQuantity > 0)
            {
                stockUpdates.Add(new StockUpdateItem
                {
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.ReceivedQuantity.Value
                });
            }
        }

        po.Status = PurchaseOrderStatus.Delivered;
        po.DeliveredAt = DateTime.UtcNow;
        po.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(po);

        var inventorySuccess = await _inventoryService.AddStockAsync(po.StoreId, po.Id, stockUpdates);
        if (!inventorySuccess)
            throw new Exception("Cross-service call to Inventory failed. Aborting transaction.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
