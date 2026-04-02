using Shift.Application.Common.Interfaces;
using Shift.Infrastructure.Persistence;

namespace Shift.Infrastructure.Repositories;

public class UnitOfWork(ShiftDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => dbContext.SaveChangesAsync(cancellationToken);
}
