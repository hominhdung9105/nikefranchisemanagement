using Payment.Domain.Entities;
using Payment.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Payment.Application.Interface.Repositories
{
    public interface IRefundRepository
    {
        Task<Refund?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Refund>> GetAllAsync();
        Task<Refund> AddAsync(Refund entity);
        Task UpdateAsync(Refund entity);
        Task DeleteAsync(Refund entity);
        Task<IReadOnlyList<Refund>> GetRefundsByPaymentIdAsync(Guid paymentId);
        Task<Refund?> GetRefundByReturnRequestIdAsync(Guid returnRequestId);
        Task<IReadOnlyList<Refund>> GetRefundsByStatusAsync(RefundStatus status);
    }
}
