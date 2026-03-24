using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Franchisee.Commands;

public record CreateFranchiseePurchaseOrderCommand(Guid FranchiseeId, Guid StoreId, CreatePurchaseOrderRequest Request) : IRequest<PurchaseOrderDto>;

public class CreateFranchiseePurchaseOrderCommandHandler
    : IRequestHandler<CreateFranchiseePurchaseOrderCommand, PurchaseOrderDto>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFranchiseePurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto> Handle(CreateFranchiseePurchaseOrderCommand request, CancellationToken cancellationToken)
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
