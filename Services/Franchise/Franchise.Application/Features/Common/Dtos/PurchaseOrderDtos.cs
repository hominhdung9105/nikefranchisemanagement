namespace Franchise.Application.Features.Common.Dtos;
{
    public class CreatePurchaseOrderRequest
    {
        public Guid StoreId { get; set; }
        public string Note { get; set; } = string.Empty;
        public List<PurchaseOrderItemRequest> Items { get; set; } = new();
    }

    public class PurchaseOrderItemRequest
    {
        public Guid ProductVariantId { get; set; }
        public int RequestedQuantity { get; set; }
    }

    public class CreatePurchaseOrderResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
