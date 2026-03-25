using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Franchisee.Queries;

public record GetFranchiseePurchaseOrdersQuery(Guid FranchiseeId, PurchaseOrderFilterDto Filter)
    : IRequest<PagedResult<PurchaseOrderDto>>;

public class GetFranchiseePurchaseOrdersQueryHandler
    : IRequestHandler<GetFranchiseePurchaseOrdersQuery, PagedResult<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetFranchiseePurchaseOrdersQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PagedResult<PurchaseOrderDto>> Handle(GetFranchiseePurchaseOrdersQuery request, CancellationToken cancellationToken)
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

public record GetFranchiseePurchaseOrderByIdQuery(Guid Id, Guid FranchiseeId) : IRequest<PurchaseOrderDto?>;

public class GetFranchiseePurchaseOrderByIdQueryHandler
    : IRequestHandler<GetFranchiseePurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IInventoryIntegrationService _inventoryIntegrationService;

    public GetFranchiseePurchaseOrderByIdQueryHandler(
        IPurchaseOrderRepository repository,
        IInventoryIntegrationService inventoryIntegrationService)
    {
        _repository = repository;
        _inventoryIntegrationService = inventoryIntegrationService;
    }

    public async Task<PurchaseOrderDto?> Handle(GetFranchiseePurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return null;

        if (po.FranchiseeId != request.FranchiseeId)
            throw new UnauthorizedAccessException("You are not authorized to view this purchase order.");

        return await po.ToDtoAsync(_inventoryIntegrationService, cancellationToken);
    }
}

public record GetFranchiseePurchaseOrderForEditQuery(Guid Id, Guid FranchiseeId, Guid StoreId)
    : IRequest<PurchaseOrderEditDataDto?>;

public class GetFranchiseePurchaseOrderForEditQueryHandler
    : IRequestHandler<GetFranchiseePurchaseOrderForEditQuery, PurchaseOrderEditDataDto?>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetFranchiseePurchaseOrderForEditQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<PurchaseOrderEditDataDto?> Handle(GetFranchiseePurchaseOrderForEditQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return null;

        if (po.FranchiseeId != request.FranchiseeId || po.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to edit this purchase order.");

        var utcNow = DateTime.UtcNow;
        if (!PurchaseOrderRules.CanEdit(po, utcNow))
            throw new InvalidOperationException("This purchase order can only be edited within 60 minutes after it was created and while it is still Submitted.");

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
