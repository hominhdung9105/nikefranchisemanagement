namespace Payment.Application.Dtos.Payments.Requests;

public class InitVnPayInternalRequest
{
    public Guid OrderId { get; set; }
    public string TargetType { get; set; } = "Order"; // Default to backward compatibility
    public string OrderCode { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public decimal Amount { get; set; }
    public Guid CreatedBy { get; set; }
    public string ReturnUrl { get; set; } = string.Empty;
    public string? ClientIp { get; set; }
}
