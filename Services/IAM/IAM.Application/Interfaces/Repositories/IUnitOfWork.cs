using System;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAuthRepository Auth { get; }
        IRoleRepository Roles { get; }
        Task<int> SaveChangesAsync();
    }
}
