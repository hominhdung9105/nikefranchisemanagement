namespace Order.Application.Interface.Services
{
    /// <summary>
    /// HTTP Client to call Payment Service internal APIs
    /// </summary>
    public interface IPaymentServiceClient
    {
        /// <summary>
        /// Create payment record in Payment Service
        /// </summary>
        Task<bool> CreatePaymentRecordAsync(Guid orderId, string orderNumber, decimal amount, string paymentMethod);
    }
}
