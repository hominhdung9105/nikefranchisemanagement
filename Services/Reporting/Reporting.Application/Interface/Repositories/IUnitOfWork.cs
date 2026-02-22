using System;

namespace Reporting.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAuditLogRepository AuditLogs { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
