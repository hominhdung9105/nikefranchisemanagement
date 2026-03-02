using Microsoft.EntityFrameworkCore;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Infrastructure.Repositories
{
    public class RefundRepository : IRefundRepository
    {
        private readonly PaymentDbContext _context;

        public RefundRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<Refund?> GetByIdAsync(Guid id)
        {
            return await _context.Refunds.FindAsync(id);
        }

        public async Task<IReadOnlyList<Refund>> GetAllAsync()
        {
            return await _context.Refunds.ToListAsync();
        }

        public async Task<Refund> AddAsync(Refund entity)
        {
            await _context.Refunds.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Refund entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Refund entity)
        {
            _context.Refunds.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<Refund>> GetRefundsByPaymentIdAsync(Guid paymentId)
        {
            return await _context.Refunds
                .Where(r => r.PaymentId == paymentId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Refund?> GetRefundByReturnRequestIdAsync(Guid returnRequestId)
        {
            return await _context.Refunds
                .FirstOrDefaultAsync(r => r.ReturnRequestId == returnRequestId);
        }

        public async Task<IReadOnlyList<Refund>> GetRefundsByStatusAsync(RefundStatus status)
        {
            return await _context.Refunds
                .Where(r => r.Status == status)
                .Include(r => r.Payment)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
