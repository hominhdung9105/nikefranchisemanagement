using Microsoft.EntityFrameworkCore.Storage;
using Payment.Application.Interface.Repositories;
using Payment.Infrastructure.Persistence;
using System;

namespace Payment.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PaymentDbContext _context;
        private IPaymentRepository? _payments;
        private IRefundRepository? _refunds;
        private IProcessedEventRepository? _processedEvents;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(PaymentDbContext context)
        {
            _context = context;
        }

        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
        public IRefundRepository Refunds => _refunds ??= new RefundRepository(_context);
        public IProcessedEventRepository ProcessedEvents => _processedEvents ??= new ProcessedEventRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
