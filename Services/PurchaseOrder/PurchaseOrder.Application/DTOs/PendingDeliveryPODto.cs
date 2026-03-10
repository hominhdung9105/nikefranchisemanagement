namespace PurchaseOrder.Application.DTOs
{
    public class PendingDeliveryPODto
    {
        public Guid PurchaseOrderId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime? ShippedAt { get; set; }
    }
}
