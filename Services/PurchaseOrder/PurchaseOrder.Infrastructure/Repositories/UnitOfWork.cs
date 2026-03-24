using PurchaseOrder.Infrastructure.Persistence;

namespace PurchaseOrder.Infrastructure.Repositories
{
    public class UnitOfWork : PurchaseOrder.Application.Common.Interfaces.Repositories.IUnitOfWork
    {
        private readonly PurchaseOrderDbContext _context;

        public UnitOfWork(PurchaseOrderDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
