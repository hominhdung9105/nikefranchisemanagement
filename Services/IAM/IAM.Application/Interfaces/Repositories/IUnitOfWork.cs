using System;

namespace IAM.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAuthRepository Auth { get; }
        IRoleRepository Roles { get; }
        IFranchiseeProfileRepository FranchiseeProfiles { get; }
        Task<int> SaveChangesAsync();
    }
}
