using Microsoft.EntityFrameworkCore;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<Payment.Domain.Entities.Payment?> GetByIdAsync(Guid id)
        {
            return await _context.Payments.FindAsync(id);
        }

        public async Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetAllAsync()
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment.Domain.Entities.Payment> AddAsync(Payment.Domain.Entities.Payment entity)
        {
            await _context.Payments.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Payment.Domain.Entities.Payment entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Payment.Domain.Entities.Payment entity)
        {
            _context.Payments.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<Payment.Domain.Entities.Payment?> GetByOrderIdAsync(Guid orderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }

        public async Task<Payment.Domain.Entities.Payment?> GetByTransactionCodeAsync(string transactionCode)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.TransactionCode == transactionCode);
        }

        public async Task<Payment.Domain.Entities.Payment?> GetPaymentWithRefundsAsync(Guid id)
        {
            return await _context.Payments
                .Include(p => p.Refunds)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetPaymentsByStatusAsync(PaymentTransactionStatus status)
        {
            return await _context.Payments
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Payment.Domain.Entities.Payment>> GetPaymentsByMethodAsync(PaymentMethod method)
        {
            return await _context.Payments
                .Where(p => p.Method == method)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }
    }
}
