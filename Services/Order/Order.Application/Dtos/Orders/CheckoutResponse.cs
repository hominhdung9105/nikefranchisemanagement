using System;

namespace Order.Application.Dtos.Orders
{
    public class CheckoutResponse
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        
        /// <summary>
        /// Payment URL for online payment (if applicable)
        /// </summary>
        public string? PaymentUrl { get; set; }
        
        public string Message { get; set; } = string.Empty;
    }
}
