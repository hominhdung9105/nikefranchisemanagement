using Microsoft.EntityFrameworkCore.Storage;
using Reporting.Application.Common.Interfaces.Repositories;
using Reporting.Infrastructure.Persistence;
using System;

namespace Reporting.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ReportingDbContext _context;
        private IAuditLogRepository? _auditLogs;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ReportingDbContext context)
        {
            _context = context;
        }

        public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_context);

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
