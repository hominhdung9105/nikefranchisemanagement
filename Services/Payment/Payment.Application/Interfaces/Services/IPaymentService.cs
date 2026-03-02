using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Dtos.Payments.Responses;

namespace Payment.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentDto?> GetByIdAsync(Guid id);
        Task<PaymentDto?> GetByOrderIdAsync(Guid orderId);
        Task<PaymentDto> CreateOfflinePaymentAsync(CreateOfflinePaymentRequest request);
        Task<CreateVnPayPaymentResponse> CreateVnPayPaymentAsync(CreateVnPayPaymentRequest request, string clientIp);
        Task<PaymentDto> ProcessVnPayIpnAsync(IReadOnlyDictionary<string, string?> queryParams);

        /// <summary>
        /// Internal API: Create payment record for an order (called by Order Service after checkout)
        /// </summary>
        Task<PaymentDto> CreatePaymentRecordAsync(CreatePaymentRecordRequest request);
    }
}
