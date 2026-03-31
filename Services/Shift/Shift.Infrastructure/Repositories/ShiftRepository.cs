using Microsoft.EntityFrameworkCore;
using Shift.Application.Common.Interfaces;
using Shift.Domain.Entities;
using Shift.Infrastructure.Persistence;

namespace Shift.Infrastructure.Repositories;

public class ShiftRepository(ShiftDbContext dbContext) : IShiftRepository
{
    public Task<WorkShift?> GetByIdAsync(Guid id)
        => dbContext.WorkShifts.FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<WorkShift>> GetByStoreAsync(Guid storeId, DateTime? from, DateTime? to)
        => ApplyRange(dbContext.WorkShifts.Where(x => x.StoreId == storeId), from, to)
            .OrderBy(x => x.StartAt)
            .ToListAsync();

    public Task<List<WorkShift>> GetByStaffAsync(Guid storeId, Guid staffUserId, DateTime? from, DateTime? to)
        => ApplyRange(
                dbContext.WorkShifts.Where(x => x.StoreId == storeId && x.StaffUserId == staffUserId),
                from,
                to)
            .OrderBy(x => x.StartAt)
            .ToListAsync();

    public Task<bool> HasOverlapAsync(Guid storeId, Guid staffUserId, DateTime startAt, DateTime endAt, Guid? excludeId = null)
        => dbContext.WorkShifts.AnyAsync(x =>
            x.StoreId == storeId &&
            x.StaffUserId == staffUserId &&
            (!excludeId.HasValue || x.Id != excludeId.Value) &&
            startAt < x.EndAt &&
            endAt > x.StartAt);

    public async Task AddAsync(WorkShift shift)
    {
        await dbContext.WorkShifts.AddAsync(shift);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(WorkShift shift)
    {
        dbContext.WorkShifts.Update(shift);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(WorkShift shift)
    {
        dbContext.WorkShifts.Remove(shift);
        await dbContext.SaveChangesAsync();
    }

    private static IQueryable<WorkShift> ApplyRange(IQueryable<WorkShift> query, DateTime? from, DateTime? to)
    {
        if (from.HasValue)
            query = query.Where(x => x.EndAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.StartAt <= to.Value);

        return query;
    }
}
