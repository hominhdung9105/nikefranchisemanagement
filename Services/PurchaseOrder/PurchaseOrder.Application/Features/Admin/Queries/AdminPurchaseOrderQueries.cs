using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Admin.Queries;

public record GetPurchaseOrdersQuery(PurchaseOrderFilterDto Filter) : IRequest<PagedResult<PurchaseOrderDto>>;

public class GetPurchaseOrdersQueryHandler : IRequestHandler<GetPurchaseOrdersQuery, PagedResult<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetPurchaseOrdersQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PagedResult<PurchaseOrderDto>> Handle(GetPurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPurchaseOrdersAsync(
            request.Filter.FranchiseeId,
            request.Filter.StoreId,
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

public record GetPurchaseOrderByIdQuery(Guid Id) : IRequest<PurchaseOrderDto?>;

public class GetPurchaseOrderByIdQueryHandler : IRequestHandler<GetPurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetPurchaseOrderByIdQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PurchaseOrderDto?> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        return purchaseOrder == null
            ? null
            : await purchaseOrder.ToDtoAsync(_inventoryIntegrationService, cancellationToken);
    }
}
