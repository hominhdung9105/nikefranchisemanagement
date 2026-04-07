namespace Payment.Application.Dtos.Payments.Requests;

public class CreateCashPaymentRequest
{
    public Guid OrderId { get; set; }
    public string TargetType { get; set; } = "Order"; // Default to backward compatibility
    public string OrderCode { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public decimal Amount { get; set; }
    public Guid CreatedBy { get; set; }
}
