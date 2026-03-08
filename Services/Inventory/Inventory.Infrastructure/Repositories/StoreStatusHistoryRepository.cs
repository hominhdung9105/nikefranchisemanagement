using Inventory.Application.Interface.Repositories;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories
{
    public class StoreStatusHistoryRepository : IStoreStatusHistoryRepository
    {
        private readonly InventoryDbContext _context;

        public StoreStatusHistoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(StoreStatusHistory history)
        {
            await _context.StoreStatusHistories.AddAsync(history);
            // SaveChanges is intentionally NOT called here — caller (UnitOfWork/service) handles commit
        }
    }
}
