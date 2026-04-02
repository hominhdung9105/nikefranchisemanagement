using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;
using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Internal.Queries;

public record GetInternalPurchaseOrdersByFranchiseeQuery(Guid FranchiseeId, PurchaseOrderFilterDto Filter)
    : IRequest<PagedResult<PurchaseOrderDto>>;

public class GetInternalPurchaseOrdersByFranchiseeQueryHandler
    : IRequestHandler<GetInternalPurchaseOrdersByFranchiseeQuery, PagedResult<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetInternalPurchaseOrdersByFranchiseeQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PagedResult<PurchaseOrderDto>> Handle(GetInternalPurchaseOrdersByFranchiseeQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPurchaseOrdersAsync(
            request.FranchiseeId,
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

public record GetInternalPurchaseOrderCountByFranchiseeQuery(Guid FranchiseeId, PurchaseOrderFilterDto Filter) : IRequest<int>;

public class GetInternalPurchaseOrderCountByFranchiseeQueryHandler
    : IRequestHandler<GetInternalPurchaseOrderCountByFranchiseeQuery, int>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetInternalPurchaseOrderCountByFranchiseeQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(GetInternalPurchaseOrderCountByFranchiseeQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPurchaseOrdersAsync(
            request.FranchiseeId,
            request.Filter.StoreId,
            request.Filter.Status,
            request.Filter.FromDate,
            request.Filter.ToDate,
            request.Filter.Page,
            request.Filter.PageSize);

        return result.TotalCount;
    }
}

public record GetPendingShippedByStoreQuery(Guid StoreId) : IRequest<List<PendingDeliveryPODto>>;

public class GetPendingShippedByStoreQueryHandler : IRequestHandler<GetPendingShippedByStoreQuery, List<PendingDeliveryPODto>>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetPendingShippedByStoreQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PendingDeliveryPODto>> Handle(GetPendingShippedByStoreQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPurchaseOrdersAsync(
            null,
            request.StoreId,
            PurchaseOrderStatus.Shipped,
            null,
            null,
            1,
            500);

        return result.Items
            .OrderByDescending(x => x.ShippedAt)
            .Select(x => new PendingDeliveryPODto
            {
                PurchaseOrderId = x.Id,
                Code = x.Code,
                Status = x.Status.ToString(),
                TotalAmount = x.TotalAmount,
                ShippedAt = x.ShippedAt
            })
            .ToList();
    }
}

public record GetInternalPurchaseOrderByIdQuery(Guid Id) : IRequest<PurchaseOrderDto?>;

public class GetInternalPurchaseOrderByIdQueryHandler : IRequestHandler<GetInternalPurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetInternalPurchaseOrderByIdQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PurchaseOrderDto?> Handle(GetInternalPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        return po == null
            ? null
            : await po.ToDtoAsync(_inventoryIntegrationService, cancellationToken);
    }
}
