using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Queries.GetFranchiseePurchaseOrders;

public class GetFranchiseePurchaseOrdersQuery : IRequest<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>>
{
    public Guid FranchiseeId { get; set; }
    public PurchaseOrderFilterDto Filter { get; set; } = new();

    public GetFranchiseePurchaseOrdersQuery(Guid franchiseeId, PurchaseOrderFilterDto filter)
    {
        FranchiseeId = franchiseeId;
        Filter = filter;
    }
}

public class GetFranchiseePurchaseOrdersQueryHandler : IRequestHandler<GetFranchiseePurchaseOrdersQuery, ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseePurchaseOrdersQueryHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>> Handle(GetFranchiseePurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        var result = await _integrationService.GetPurchaseOrdersByFranchiseeAsync(request.FranchiseeId, request.Filter);

        var response = new PagedResult<FranchiseePurchaseOrderResponse>
        {
            Items = result.Items.Select(po => new FranchiseePurchaseOrderResponse
            {
                Id = po.Id,
                Code = po.Code,
                StoreId = po.StoreId,
                StoreName = po.StoreName,
                Status = po.Status,
                TotalAmount = po.TotalAmount,
                CreatedAt = po.CreatedAt,
                Items = po.Items.Select(i => new FranchiseePurchaseOrderItemResponse
                {
                    ProductId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    Quantity = i.RequestedQuantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.RequestedQuantity * i.UnitPrice
                }).ToList()
            }).ToList(),
            TotalCount = result.TotalCount,
            Page = request.Filter.Page,
            PageSize = request.Filter.PageSize
        };

        return ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>.Success(response);
    }
}

public class GetFranchiseePurchaseOrderByIdQuery : IRequest<ApiResponse<FranchiseePurchaseOrderResponse>>
{
    public Guid Id { get; set; }
    public Guid FranchiseeId { get; set; }

    public GetFranchiseePurchaseOrderByIdQuery(Guid id, Guid franchiseeId)
    {
        Id = id;
        FranchiseeId = franchiseeId;
    }
}

public class GetFranchiseePurchaseOrderByIdQueryHandler : IRequestHandler<GetFranchiseePurchaseOrderByIdQuery, ApiResponse<FranchiseePurchaseOrderResponse>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public GetFranchiseePurchaseOrderByIdQueryHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<FranchiseePurchaseOrderResponse>> Handle(GetFranchiseePurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var po = await _integrationService.GetPurchaseOrderByIdAsync(request.Id);
        if (po == null)
            return ApiResponse<FranchiseePurchaseOrderResponse>.Fail("Purchase order not found");

        var stores = await _integrationService.GetStoresByFranchiseeAsync(request.FranchiseeId);
        var storeIds = stores.Select(s => s.Id).ToList();

        if (!storeIds.Contains(po.StoreId))
            return ApiResponse<FranchiseePurchaseOrderResponse>.Fail("Purchase order not found or does not belong to current franchisee");

        var response = new FranchiseePurchaseOrderResponse
        {
            Id = po.Id,
            Code = po.Code,
            StoreId = po.StoreId,
            StoreName = po.StoreName,
            Status = po.Status,
            TotalAmount = po.TotalAmount,
            CreatedAt = po.CreatedAt,
            Items = po.Items.Select(i => new FranchiseePurchaseOrderItemResponse
            {
                ProductId = i.ProductVariantId,
                ProductName = i.ProductName,
                Quantity = i.RequestedQuantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.RequestedQuantity * i.UnitPrice
            }).ToList()
        };

        return ApiResponse<FranchiseePurchaseOrderResponse>.Success(response);
    }
}
