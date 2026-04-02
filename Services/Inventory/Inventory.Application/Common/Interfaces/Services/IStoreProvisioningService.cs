namespace Inventory.Application.Common.Interfaces.Services;

public interface IStoreProvisioningService
{
    Task EnsureNewStoreProvisionedAsync(Guid storeId, CancellationToken cancellationToken = default);
    Task EnsureStoreInventoriesInitializedAsync(Guid storeId, CancellationToken cancellationToken = default);
}
