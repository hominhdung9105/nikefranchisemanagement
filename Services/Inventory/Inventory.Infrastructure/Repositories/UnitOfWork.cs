using Microsoft.EntityFrameworkCore.Storage;
using Inventory.Application.Common.Interfaces;
using Inventory.Infrastructure.Persistence;
using System;

namespace Inventory.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InventoryDbContext _context;
        private IStoreRepository? _stores;
        private IInspectorProfileRepository? _inspectorProfiles;
        private IStoreInventoryRepository? _storeInventories;
        private IInventoryTransactionRepository? _inventoryTransactions;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(InventoryDbContext context)
        {
            _context = context;
        }

        public IStoreRepository Stores => _stores ??= new StoreRepository(_context);
        public IInspectorProfileRepository InspectorProfiles => _inspectorProfiles ??= new InspectorProfileRepository(_context);
        public IStoreInventoryRepository StoreInventories => _storeInventories ??= new StoreInventoryRepository(_context);
        public IInventoryTransactionRepository InventoryTransactions => _inventoryTransactions ??= new InventoryTransactionRepository(_context);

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
