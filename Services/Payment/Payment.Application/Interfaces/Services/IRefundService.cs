using Payment.Application.Dtos.Refunds.Requests;
using Payment.Application.Dtos.Refunds.Responses;

namespace Payment.Application.Interfaces.Services
{
    public interface IRefundService
    {
        Task<RefundDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<RefundDto>> GetByPaymentIdAsync(Guid paymentId);
        Task<RefundDto> CreateRefundAsync(CreateRefundRequest request);
    }
}
