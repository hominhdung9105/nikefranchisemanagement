using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;

namespace PurchaseOrder.Application.Features.Franchisee.Queries;

public record GetFranchiseePurchaseOrdersQuery(Guid FranchiseeId, PurchaseOrderFilterDto Filter)
    : IRequest<PagedResult<PurchaseOrderDto>>;

public class GetFranchiseePurchaseOrdersQueryHandler
    : IRequestHandler<GetFranchiseePurchaseOrdersQuery, PagedResult<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetFranchiseePurchaseOrdersQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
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
            Items = result.Items.Select(x => x.ToDto()),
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

    public GetFranchiseePurchaseOrderByIdQueryHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<PurchaseOrderDto?> Handle(GetFranchiseePurchaseOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var po = await _repository.GetByIdAsync(request.Id);
        if (po == null)
            return null;

        if (po.FranchiseeId != request.FranchiseeId)
            throw new UnauthorizedAccessException("You are not authorized to view this purchase order.");

        return po.ToDto();
    }
}
