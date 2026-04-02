using Order.Domain.Enums;

namespace Order.Application.DTOs
{
    public class CreateOrderDto
    {
        public PaymentMethod PaymentMethod { get; set; }
        public List<OrderItemCreateDto> Items { get; set; } = new List<OrderItemCreateDto>();
    }

    public class OrderItemCreateDto
    {
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
        // Client might pass the RowVersion they got when scanning the item, to catch conflicts early.
        public byte[]? RowVersion { get; set; } 
    }

    public class OrderResponseDto
    {
        public Guid OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal RoyaltyFee { get; set; }
        public decimal NetRevenue { get; set; }
        public bool AwaitingVnPayPayment { get; set; }
    }
}
