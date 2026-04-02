using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Features.Common;
using PurchaseOrder.Application.Features.Common.Dtos;

namespace PurchaseOrder.Application.Features.Franchisee.Queries;

/// <summary>
/// Returns the current items of a Manager-created PO so the FE can pre-populate
/// the edit form. Validates that the PO belongs to the Franchisee and is in an
/// editable status (PendingFranchiseeApproval or Submitted).
/// </summary>
public record GetManagerCreatedPOForEditQuery(Guid Id, Guid FranchiseeId, Guid StoreId)
    : IRequest<PurchaseOrderEditDataDto?>;

public class GetManagerCreatedPOForEditQueryHandler
    : IRequestHandler<GetManagerCreatedPOForEditQuery, PurchaseOrderEditDataDto?>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetManagerCreatedPOForEditQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<PurchaseOrderEditDataDto?> Handle(GetManagerCreatedPOForEditQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return null;

        if (po.FranchiseeId != request.FranchiseeId || po.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to edit this purchase order.");

        var utcNow = DateTime.UtcNow;
        if (!PurchaseOrderRules.CanEditManagerCreatedPO(po, utcNow))
            throw new InvalidOperationException(
                $"Cannot edit this purchase order. Current status is '{po.Status}'. " +
                "Only orders with status PendingFranchiseeApproval or Submitted can be edited within 60 minutes of creation.");

        return new PurchaseOrderEditDataDto
        {
            Id = po.Id,
            Code = po.Code,
            Status = po.Status,
            Note = po.Note,
            Items = po.Items.Select(i => new POItemCreateDto
            {
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductName,
                SKU = i.SKU,
                RequestedQuantity = i.RequestedQuantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
}
