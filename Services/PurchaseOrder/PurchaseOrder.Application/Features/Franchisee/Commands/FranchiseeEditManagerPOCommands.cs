using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Franchisee.Commands;

/// <summary>
/// Allows a Franchisee to update items on a Manager-created PO, as long as
/// the PO is still in PendingFranchiseeApproval or Submitted status.
/// No time‑window restriction applies here – the Franchisee owns the decision
/// until the Admin acts on the order.
/// </summary>
public record UpdateManagerCreatedPOCommand(Guid Id, Guid FranchiseeId, Guid StoreId, UpdatePurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto?>;

public class UpdateManagerCreatedPOCommandHandler
    : IRequestHandler<UpdateManagerCreatedPOCommand, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IProductCatalogService _productCatalogService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateManagerCreatedPOCommandHandler(
        IPurchaseOrderRepository repository,
        IProductCatalogService productCatalogService,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _productCatalogService = productCatalogService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto?> Handle(UpdateManagerCreatedPOCommand request, CancellationToken cancellationToken)
    {
        PurchaseOrderCommandRules.ValidateUpdateRequest(request.StoreId, request.Request.Items);

        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return null;

        if (purchaseOrder.FranchiseeId != request.FranchiseeId || purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to edit this purchase order.");

        var utcNow = DateTime.UtcNow;
        if (!PurchaseOrderRules.CanEditManagerCreatedPO(purchaseOrder, utcNow))
            throw new InvalidOperationException(
                $"Cannot edit this purchase order. Current status is '{purchaseOrder.Status}'. " +
                "Only orders with status PendingFranchiseeApproval or Submitted can be edited within 60 minutes of creation.");
        var itemSnapshots = await PurchaseOrderCommandRules.BuildItemSnapshotsAsync(
            request.Request.Items,
            _productCatalogService,
            allowZeroQuantity: true,
            cancellationToken);

        PurchaseOrderCommandRules.ReplacePurchaseOrderItems(
            purchaseOrder,
            itemSnapshots,
            request.Request.Note,
            utcNow);

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}
