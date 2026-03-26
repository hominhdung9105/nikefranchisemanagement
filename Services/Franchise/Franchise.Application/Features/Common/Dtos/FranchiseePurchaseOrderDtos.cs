using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
{
    public class FranchiseePurchaseOrderResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<FranchiseePurchaseOrderItemResponse> Items { get; set; } = new();
    }

    //public class FranchiseePurchaseOrderItemResponse
    //{
    //    public Guid ProductVariantId { get; set; }
    //    public string ProductName { get; set; } = string.Empty;
    //    public string SKU { get; set; } = string.Empty;
    //    public int RequestedQuantity { get; set; }
    //    public int? ApprovedQuantity { get; set; }
    //    public int? ReceivedQuantity { get; set; }
    //    public decimal UnitPrice { get; set; }
    //}
    public class FranchiseePurchaseOrderItemResponse
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class PurchaseOrderFilterDto : PaginationRequest
    {
        public PurchaseOrderFilterDto()
        {
            PageSize = 10;
        }

        public Guid? StoreId { get; set; }
        public string? Status { get; set; } // Submitted | Approved | Rejected | Shipped | Delivered
    }
}
