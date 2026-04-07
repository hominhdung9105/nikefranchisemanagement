using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;

namespace PurchaseOrder.Application.Features.Internal.Commands;

public record CompletePurchaseOrderPaymentCommand(Guid PurchaseOrderId) : IRequest<bool>;

public class CompletePurchaseOrderPaymentCommandHandler : IRequestHandler<CompletePurchaseOrderPaymentCommand, bool>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CompletePurchaseOrderPaymentCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(CompletePurchaseOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        var purchaseOrder = await _repository.GetByIdAsync(request.PurchaseOrderId);
        if (purchaseOrder == null)
            return false;

        if (purchaseOrder.Status != Domain.Enums.PurchaseOrderStatus.AwaitingPayment && 
            purchaseOrder.Status != Domain.Enums.PurchaseOrderStatus.Approved)
        {
            // Already paid or in a state that doesn't allow payment
            return true;
        }

        purchaseOrder.Status = Domain.Enums.PurchaseOrderStatus.Paid;
        purchaseOrder.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
