using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.DTOs
{
    public class PurchaseOrderDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public Guid FranchiseeId { get; set; }
        public Guid StoreId { get; set; }
        public PurchaseOrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public string? Note { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public string? AdminReviewNote { get; set; }
        public string RejectReason { get; set; } = string.Empty;
        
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
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    // DTOs for creating purchase order
    public class CreatePurchaseOrderDto
    {
        public Guid FranchiseeId { get; set; }
        public Guid StoreId { get; set; }
        public string Note { get; set; } = string.Empty;
        public List<POItemCreateDto> Items { get; set; } = new();
    }

    public class POItemCreateDto
    {
        public Guid ProductVariantId { get; set; }
        public int RequestedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ProductName { get; set; } = "Test Product";
        public string SKU { get; set; } = "TEST-SKU";
    }

    public class AdminPOFilter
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
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class RejectPurchaseOrderDto
    {
        public string RejectReason { get; set; } = string.Empty;
    }

    public class ApprovePurchaseOrderDto
    {
        public List<POItemApprovalDto> Items { get; set; } = new List<POItemApprovalDto>();
    }

    public class POItemApprovalDto
    {
        public Guid PurchaseOrderItemId { get; set; }
        public int ApprovedQuantity { get; set; }
    }

    public class DeliverPurchaseOrderDto
    {
        public string? Note { get; set; }
        public List<POItemDeliveryDto> Items { get; set; } = new List<POItemDeliveryDto>();
    }

    public class POItemDeliveryDto
    {
        public Guid PurchaseOrderItemId { get; set; }
        public int ReceivedQuantity { get; set; }
    }
}
