using Franchise.Application.Common.Interfaces.Repositories;

namespace Franchise.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IConstructionProgressRepository ConstructionProgress { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
