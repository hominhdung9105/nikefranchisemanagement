using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Admin.Commands;

public record ApprovePurchaseOrderCommand(Guid Id, ApprovePurchaseOrderRequest Request, Guid AdminUserId) : IRequest<bool>;

public class ApprovePurchaseOrderCommandHandler : IRequestHandler<ApprovePurchaseOrderCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ApprovePurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(ApprovePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return false;

        if (po.Status != PurchaseOrderStatus.Submitted)
            throw new InvalidOperationException($"Cannot approve. Current status is {po.Status}");

        decimal newTotalAmount = 0;
        foreach (var approvedItem in request.Request.Items)
        {
            var item = po.Items.FirstOrDefault(i => i.Id == approvedItem.PurchaseOrderItemId);
            if (item == null)
                throw new ArgumentException($"Item {approvedItem.PurchaseOrderItemId} not found in this PO.");

            if (approvedItem.ApprovedQuantity < 0 || approvedItem.ApprovedQuantity > item.RequestedQuantity)
                throw new ArgumentException(
                    $"Invalid approved quantity for item {item.ProductName}. Cannot exceed {item.RequestedQuantity} or be negative.");

            item.ApprovedQuantity = approvedItem.ApprovedQuantity;
            newTotalAmount += item.ApprovedQuantity.Value * item.UnitPrice;
        }

        po.TotalAmount = newTotalAmount;
        po.Status = PurchaseOrderStatus.Approved;
        po.ApprovedBy = request.AdminUserId;
        po.ApprovedAt = DateTime.UtcNow;
        po.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(po);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public record RejectPurchaseOrderCommand(Guid Id, RejectPurchaseOrderRequest Request) : IRequest<bool>;

public class RejectPurchaseOrderCommandHandler : IRequestHandler<RejectPurchaseOrderCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(RejectPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Request.RejectReason))
            throw new ArgumentException("Reject reason is required.", nameof(request.Request.RejectReason));

        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return false;

        if (po.Status != PurchaseOrderStatus.Submitted)
            throw new InvalidOperationException($"Cannot reject. Current status is {po.Status}");

        po.Status = PurchaseOrderStatus.Rejected;
        po.RejectReason = request.Request.RejectReason;
        po.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(po);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public record ShipPurchaseOrderCommand(Guid Id) : IRequest<bool>;

public class ShipPurchaseOrderCommandHandler : IRequestHandler<ShipPurchaseOrderCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ShipPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(ShipPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return false;

        if (po.Status != PurchaseOrderStatus.Approved)
            throw new InvalidOperationException($"Cannot ship. Current status is {po.Status}");

        po.Status = PurchaseOrderStatus.Shipped;
        po.ShippedAt = DateTime.UtcNow;
        po.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(po);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
