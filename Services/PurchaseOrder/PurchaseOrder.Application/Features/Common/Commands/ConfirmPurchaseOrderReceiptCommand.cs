using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Common.Commands;

public record ConfirmPurchaseOrderReceiptCommand(Guid Id, DeliverPurchaseOrderRequest Request, Guid StoreId) : IRequest<bool>;

public class ConfirmPurchaseOrderReceiptCommandHandler : IRequestHandler<ConfirmPurchaseOrderReceiptCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryIntegrationService _inventoryService;

    public ConfirmPurchaseOrderReceiptCommandHandler(
        IPurchaseOrderRepository repository,
        IUnitOfWork unitOfWork,
        IInventoryIntegrationService inventoryService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _inventoryService = inventoryService;
    }

    public async Task<bool> Handle(ConfirmPurchaseOrderReceiptCommand request, CancellationToken cancellationToken)
    {
        if (request.Request.Items == null || request.Request.Items.Count == 0)
            throw new ArgumentException("At least one received item is required.");

        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return false;

        if (purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to confirm receipt for this purchase order.");

        if (purchaseOrder.Status != PurchaseOrderStatus.Shipped)
            throw new InvalidOperationException($"Cannot confirm receipt. Current status is {purchaseOrder.Status}");

        purchaseOrder.Note = string.IsNullOrWhiteSpace(request.Request.Note)
            ? purchaseOrder.Note
            : string.IsNullOrWhiteSpace(purchaseOrder.Note)
                ? request.Request.Note
                : $"{purchaseOrder.Note} | {request.Request.Note}";

        var stockUpdates = new List<StockUpdateItem>();
        foreach (var receiptItem in request.Request.Items)
        {
            var item = purchaseOrder.Items.FirstOrDefault(i => i.Id == receiptItem.PurchaseOrderItemId);
            if (item == null)
                throw new ArgumentException($"Item {receiptItem.PurchaseOrderItemId} not found in this PO.");

            if (item.ApprovedQuantity == null)
                throw new InvalidOperationException($"Item {item.ProductName} was not approved properly.");

            if (receiptItem.ReceivedQuantity < 0 || receiptItem.ReceivedQuantity > item.ApprovedQuantity.Value)
            {
                throw new ArgumentException(
                    $"Invalid received quantity for item {item.ProductName}. Cannot exceed {item.ApprovedQuantity.Value}.");
            }

            item.ReceivedQuantity = receiptItem.ReceivedQuantity;

            if (item.ReceivedQuantity > 0)
            {
                stockUpdates.Add(new StockUpdateItem
                {
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.ReceivedQuantity.Value
                });
            }
        }

        purchaseOrder.Status = PurchaseOrderStatus.Delivered;
        purchaseOrder.DeliveredAt = DateTime.UtcNow;
        purchaseOrder.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(purchaseOrder);

        var inventorySuccess = await _inventoryService.AddStockAsync(purchaseOrder.StoreId, purchaseOrder.Id, stockUpdates);
        if (!inventorySuccess)
            throw new Exception("Cross-service call to Inventory failed. Aborting transaction.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
