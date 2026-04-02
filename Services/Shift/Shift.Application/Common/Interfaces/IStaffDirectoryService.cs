namespace Shift.Application.Common.Interfaces;

public interface IStaffDirectoryService
{
    Task<bool> IsStaffInStoreAsync(Guid storeId, Guid staffUserId, CancellationToken cancellationToken);
}
