using Shift.Domain.Entities;

namespace Shift.Application.Common.Interfaces;

public interface IShiftRepository
{
    Task<WorkShift?> GetByIdAsync(Guid id);
    Task<List<WorkShift>> GetByStoreAsync(Guid storeId, DateTime? from, DateTime? to);
    Task<List<WorkShift>> GetByStaffAsync(Guid storeId, Guid staffUserId, DateTime? from, DateTime? to);
    Task<bool> HasOverlapAsync(Guid storeId, Guid staffUserId, DateTime startAt, DateTime endAt, Guid? excludeId = null);
    Task AddAsync(WorkShift shift);
    Task UpdateAsync(WorkShift shift);
    Task DeleteAsync(WorkShift shift);
}
