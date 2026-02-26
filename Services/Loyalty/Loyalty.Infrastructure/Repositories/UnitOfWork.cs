using Microsoft.EntityFrameworkCore.Storage;
using Loyalty.Application.Interface.Repositories;
using Loyalty.Infrastructure.Persistence;
using System;

namespace Loyalty.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LoyaltyDbContext _context;
        private ILoyaltyTierRepository? _loyaltyTiers;
        private ILoyaltyAccountRepository? _loyaltyAccounts;
        private IPointTransactionRepository? _pointTransactions;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(LoyaltyDbContext context)
        {
            _context = context;
        }

        public ILoyaltyTierRepository LoyaltyTiers => _loyaltyTiers ??= new LoyaltyTierRepository(_context);
        public ILoyaltyAccountRepository LoyaltyAccounts => _loyaltyAccounts ??= new LoyaltyAccountRepository(_context);
        public IPointTransactionRepository PointTransactions => _pointTransactions ??= new PointTransactionRepository(_context);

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
