using Microsoft.EntityFrameworkCore.Storage;
using Policy.Application.Interface.Repositories;
using Policy.Infrastructure.Persistence;
using System;

namespace Policy.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PolicyDbContext _context;
        private IPolicyRepository? _policies;
        private IPolicyRuleRepository? _policyRules;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(PolicyDbContext context)
        {
            _context = context;
        }

        public IPolicyRepository Policies => _policies ??= new PolicyRepository(_context);

        public IPolicyRuleRepository PolicyRules => _policyRules ??= new PolicyRuleRepository(_context);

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
