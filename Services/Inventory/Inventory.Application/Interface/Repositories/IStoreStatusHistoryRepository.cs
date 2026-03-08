using Inventory.Domain.Entities;

namespace Inventory.Application.Interface.Repositories
{
    public interface IStoreStatusHistoryRepository
    {
        Task AddAsync(StoreStatusHistory history);
    }
}
