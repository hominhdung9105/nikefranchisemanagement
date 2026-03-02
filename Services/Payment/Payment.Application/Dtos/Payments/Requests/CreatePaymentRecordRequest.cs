namespace Payment.Application.Dtos.Payments.Requests
{
    /// <summary>
    /// Internal API request to create payment record (called by Order Service after checkout)
    /// </summary>
    public class CreatePaymentRecordRequest
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        
        /// <summary>
        /// Payment method: "Online", "COD", "VNPay", "MoMo"
        /// </summary>
        public string PaymentMethod { get; set; } = "Online";
    }
}
