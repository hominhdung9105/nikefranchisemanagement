using System;

namespace Order.Domain.Entities
{
    public class ReturnRequestItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ReturnRequestId { get; set; }
        public Guid OrderItemId { get; set; }
        public int Quantity { get; set; }
        public string? Reason { get; set; }

        // Navigation properties
        public ReturnRequest ReturnRequest { get; set; } = null!;
        public OrderItem OrderItem { get; set; } = null!;
    }
}
