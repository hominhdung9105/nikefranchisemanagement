using MediatR;
using Order.Application.Dtos.Orders;
using Order.Application.Interface.Repositories;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Order.Application.Features.Orders.Queries;

public record GetPosOrderByIdQuery(Guid OrderId, Guid StoreId) : IRequest<ApiResponse<OrderDto>>;

public class GetPosOrderByIdQueryHandler : IRequestHandler<GetPosOrderByIdQuery, ApiResponse<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetPosOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<OrderDto>> Handle(GetPosOrderByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var order = await _orderRepository.GetOrderWithDetailsAsync(request.OrderId);
        if (order == null)
            throw new ApiException(ResponseError.OrderNotFound);

        if (order.StoreId != request.StoreId)
            throw new ApiException(ResponseError.StoreOwnershipInvalid);

        return ApiResponse<OrderDto>.Success(PosOrderMappings.ToDto(order));
    }
}

public record GetPosOrderByCodeQuery(string Code, Guid StoreId) : IRequest<ApiResponse<OrderDto>>;

public class GetPosOrderByCodeQueryHandler : IRequestHandler<GetPosOrderByCodeQuery, ApiResponse<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;

    public GetPosOrderByCodeQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<OrderDto>> Handle(GetPosOrderByCodeQuery request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ApiException(ResponseError.ValidationFailed);

        var order = await _orderRepository.GetByCodeAsync(request.Code.Trim());
        if (order == null)
            throw new ApiException(ResponseError.OrderNotFound);

        if (order.StoreId != request.StoreId)
            throw new ApiException(ResponseError.StoreOwnershipInvalid);

        return ApiResponse<OrderDto>.Success(PosOrderMappings.ToDto(order));
    }
}

internal static class PosOrderMappings
{
    public static OrderDto ToDto(global::Order.Domain.Entities.Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderCode = order.Code,
            StoreId = order.StoreId,
            FranchiseeId = order.FranchiseeId,
            OrderType = order.OrderType.ToString(),
            Status = order.Status.ToString(),
            PaymentMethod = order.PaymentMethod.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            SubTotal = order.SubTotal,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            RoyaltyRate = order.RoyaltyRate,
            RoyaltyFee = order.RoyaltyFee,
            NetRevenue = order.NetRevenue,
            CreatedBy = order.CreatedBy,
            Note = order.Note,
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems
                .OrderBy(item => item.ProductName)
                .ThenBy(item => item.Size)
                .Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductVariantId = item.ProductVariantId,
                    ProductName = item.ProductName,
                    SKU = item.SKU,
                    Color = item.Color,
                    Size = item.Size,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    SubTotal = item.SubTotal
                })
                .ToList()
        };
    }
}

public record GetPosOrdersQuery(Guid StoreId, PosOrderListRequest Request)
    : IRequest<ApiResponse<PagedResult<PosOrderListItemDto>>>;

public class GetPosOrdersQueryHandler
    : IRequestHandler<GetPosOrdersQuery, ApiResponse<PagedResult<PosOrderListItemDto>>>
{
    private readonly IOrderRepository _orderRepository;

    public GetPosOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ApiResponse<PagedResult<PosOrderListItemDto>>> Handle(
        GetPosOrdersQuery request,
        CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        var queryRequest = request.Request ?? new PosOrderListRequest();
        var page = queryRequest.Page <= 0 ? 1 : queryRequest.Page;
        var pageSize = queryRequest.PageSize <= 0 ? 20 : Math.Min(queryRequest.PageSize, 100);

        var orders = await _orderRepository.GetOrdersByStoreIdAsync(request.StoreId);
        var filteredOrders = orders.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(queryRequest.Query))
        {
            var query = queryRequest.Query.Trim();
            filteredOrders = filteredOrders.Where(order =>
                order.Code.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        if (TryParseOrderStatus(queryRequest.Status, out var orderStatus))
        {
            filteredOrders = filteredOrders.Where(order => order.Status == orderStatus);
        }

        if (TryParsePaymentStatus(queryRequest.PaymentStatus, out var paymentStatus))
        {
            filteredOrders = filteredOrders.Where(order => order.PaymentStatus == paymentStatus);
        }

        if (queryRequest.From.HasValue)
        {
            filteredOrders = filteredOrders.Where(order => order.CreatedAt >= queryRequest.From.Value);
        }

        if (queryRequest.To.HasValue)
        {
            filteredOrders = filteredOrders.Where(order => order.CreatedAt <= queryRequest.To.Value);
        }

        var orderedItems = filteredOrders
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new PosOrderListItemDto
            {
                OrderId = order.Id,
                OrderCode = order.Code,
                Status = order.Status.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                PaymentMethod = order.PaymentMethod.ToString(),
                TotalAmount = order.TotalAmount,
                TotalItems = order.OrderItems?.Sum(item => item.Quantity) ?? 0,
                CreatedAt = order.CreatedAt
            })
            .ToList();

        var pagedItems = orderedItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return ApiResponse<PagedResult<PosOrderListItemDto>>.Success(new PagedResult<PosOrderListItemDto>
        {
            Items = pagedItems,
            TotalCount = orderedItems.Count,
            Page = page,
            PageSize = pageSize
        });
    }

    private static bool TryParseOrderStatus(string? rawStatus, out OrderStatus status)
        => Enum.TryParse(rawStatus, true, out status);

    private static bool TryParsePaymentStatus(string? rawStatus, out PaymentStatus status)
        => Enum.TryParse(rawStatus, true, out status);
}
