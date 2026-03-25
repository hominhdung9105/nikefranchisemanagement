using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Manager.Queries;

public record GetManagerPurchaseOrdersQuery(Guid StoreId, PurchaseOrderFilterDto Filter)
    : IRequest<PagedResult<PurchaseOrderDto>>;

public class GetManagerPurchaseOrdersQueryHandler
    : IRequestHandler<GetManagerPurchaseOrdersQuery, PagedResult<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetManagerPurchaseOrdersQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PagedResult<PurchaseOrderDto>> Handle(GetManagerPurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPurchaseOrdersAsync(
            request.Filter.FranchiseeId,
            request.StoreId,
            request.Filter.Status,
            request.Filter.FromDate,
            request.Filter.ToDate,
            request.Filter.Page,
            request.Filter.PageSize);

        return new PagedResult<PurchaseOrderDto>
        {
            Items = await result.Items.ToDtosAsync(_inventoryIntegrationService, cancellationToken),
            TotalCount = result.TotalCount,
            Page = request.Filter.Page,
            PageSize = request.Filter.PageSize
        };
    }
}

public record GetManagerPurchaseOrderByIdQuery(Guid Id, Guid StoreId) : IRequest<PurchaseOrderDto?>;

public class GetManagerPurchaseOrderByIdQueryHandler
    : IRequestHandler<GetManagerPurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetManagerPurchaseOrderByIdQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PurchaseOrderDto?> Handle(GetManagerPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return null;

        if (po.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to view this purchase order.");

        return await po.ToDtoAsync(_inventoryIntegrationService, cancellationToken);
    }
}
