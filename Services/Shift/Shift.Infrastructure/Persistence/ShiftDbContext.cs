using Microsoft.EntityFrameworkCore;
using Shift.Domain.Entities;

namespace Shift.Infrastructure.Persistence;

public class ShiftDbContext(DbContextOptions<ShiftDbContext> options) : DbContext(options)
{
    public DbSet<WorkShift> WorkShifts => Set<WorkShift>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var shift = modelBuilder.Entity<WorkShift>();
        shift.ToTable("WorkShifts");
        shift.HasKey(x => x.Id);
        shift.Property(x => x.Note).HasMaxLength(1000);
        shift.HasIndex(x => new { x.StoreId, x.StaffUserId, x.StartAt, x.EndAt });
    }
}
