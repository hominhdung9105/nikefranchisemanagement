using System;

namespace Policy.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IPolicyRepository Policies { get; }
        IPolicyRuleRepository PolicyRules { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
