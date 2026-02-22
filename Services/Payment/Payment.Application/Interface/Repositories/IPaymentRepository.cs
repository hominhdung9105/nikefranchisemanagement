using Payment.Domain.Entities;
using Payment.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Payment.Application.Interface.Repositories
{
    public interface IPaymentRepository
    {
        Task<Payment.Domain.Entities.Payment?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetAllAsync();
        Task<Payment.Domain.Entities.Payment> AddAsync(Payment.Domain.Entities.Payment entity);
        Task UpdateAsync(Payment.Domain.Entities.Payment entity);
        Task DeleteAsync(Payment.Domain.Entities.Payment entity);
        Task<Payment.Domain.Entities.Payment?> GetByOrderIdAsync(Guid orderId);
        Task<Payment.Domain.Entities.Payment?> GetByTransactionCodeAsync(string transactionCode);
        Task<Payment.Domain.Entities.Payment?> GetPaymentWithRefundsAsync(Guid id);
        Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetPaymentsByStatusAsync(PaymentTransactionStatus status);
        Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetPaymentsByMethodAsync(PaymentMethod method);
    }
}
