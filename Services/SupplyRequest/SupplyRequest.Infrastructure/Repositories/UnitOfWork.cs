using Microsoft.EntityFrameworkCore.Storage;
using SupplyRequest.Application.Interface.Repositories;
using SupplyRequest.Infrastructure.Persistence;
using System;

namespace SupplyRequest.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SupplyRequestDbContext _context;
        private ISupplyRequestRepository? _supplyRequests;
        private ISupplyRequestItemRepository? _supplyRequestItems;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(SupplyRequestDbContext context)
        {
            _context = context;
        }

        public ISupplyRequestRepository SupplyRequests => _supplyRequests ??= new SupplyRequestRepository(_context);
        public ISupplyRequestItemRepository SupplyRequestItems => _supplyRequestItems ??= new SupplyRequestItemRepository(_context);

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
