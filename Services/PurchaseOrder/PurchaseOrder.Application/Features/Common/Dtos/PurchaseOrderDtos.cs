using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Common.Dtos;

public class PurchaseOrderDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public Guid FranchiseeId { get; set; }
    public Guid StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public PurchaseOrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime EditableUntil { get; set; }
    public bool IsEditable { get; set; }
    public string? Note { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string? AdminReviewNote { get; set; }
    public string RejectReason { get; set; } = string.Empty;
    public string? CancelReason { get; set; }
    public List<PurchaseOrderItemDto> Items { get; set; } = new();
}

public class PurchaseOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public int? ApprovedQuantity { get; set; }
    public int? ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public class CreatePurchaseOrderRequest
{
    public string Note { get; set; } = string.Empty;
    public List<POItemCreateDto> Items { get; set; } = new();
}

public class UpdatePurchaseOrderRequest
{
    public string Note { get; set; } = string.Empty;
    public List<POItemCreateDto> Items { get; set; } = new();
}

public class POItemCreateDto
{
    public Guid ProductVariantId { get; set; }
    public int RequestedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
}

public class PurchaseOrderItemSnapshotDto
{
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PurchaseOrderStatusDto
{
    public byte Value { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class PurchaseOrderFilterDto
{
    public Guid? FranchiseeId { get; set; }
    public Guid? StoreId { get; set; }
    public PurchaseOrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class RejectPurchaseOrderRequest
{
    public string RejectReason { get; set; } = string.Empty;
}

public class CancelPurchaseOrderRequest
{
    public string CancelReason { get; set; } = string.Empty;
}

public class PurchaseOrderEditDataDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public PurchaseOrderStatus Status { get; set; }
    public string? Note { get; set; }
    public List<POItemCreateDto> Items { get; set; } = new();
}

public class ApprovePurchaseOrderRequest
{
    public List<POItemApprovalDto> Items { get; set; } = new();
}

public class POItemApprovalDto
{
    public Guid PurchaseOrderItemId { get; set; }
    public int ApprovedQuantity { get; set; }
}

public class DeliverPurchaseOrderRequest
{
    public string? Note { get; set; }
    public List<POItemDeliveryDto> Items { get; set; } = new();
}

public class POItemDeliveryDto
{
    public Guid PurchaseOrderItemId { get; set; }
    public int ReceivedQuantity { get; set; }
}

public class PendingDeliveryPODto
{
    public Guid PurchaseOrderId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime? ShippedAt { get; set; }
}
