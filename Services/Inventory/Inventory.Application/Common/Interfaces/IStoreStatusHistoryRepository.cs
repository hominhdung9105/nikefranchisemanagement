using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces;

public interface IStoreStatusHistoryRepository
{
    Task AddAsync(StoreStatusHistory history);
}
