using Microsoft.EntityFrameworkCore;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Domain.Enums;
using PurchaseOrder.Infrastructure.Persistence;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Infrastructure.Repositories
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly PurchaseOrderDbContext _context;

        public PurchaseOrderRepository(PurchaseOrderDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<POEntity> Items, int TotalCount)> GetPurchaseOrdersAsync(
            Guid? franchiseeId, 
            Guid? storeId, 
            PurchaseOrderStatus? status, 
            DateTime? fromDate, 
            DateTime? toDate, 
            int page, 
            int pageSize)
        {
            var query = _context.PurchaseOrders.AsQueryable();

            if (franchiseeId.HasValue)
                query = query.Where(po => po.FranchiseeId == franchiseeId.Value);

            if (storeId.HasValue)
                query = query.Where(po => po.StoreId == storeId.Value);

            if (status.HasValue)
                query = query.Where(po => po.Status == status.Value);

            if (fromDate.HasValue)
                query = query.Where(po => po.CreatedAt >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(po => po.CreatedAt < toDate.Value.Date.AddDays(1));

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(po => po.Items)
                .OrderByDescending(po => po.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<POEntity?> GetByIdAsync(Guid id)
        {
            return await _context.PurchaseOrders
                .Include(po => po.Items)
                .FirstOrDefaultAsync(po => po.Id == id);
        }

        public async Task<POEntity?> GetLatestSubmittedByStoreAsync(Guid franchiseeId, Guid storeId, DateTime createdAfterUtc)
        {
            return await _context.PurchaseOrders
                .Include(po => po.Items)
                .Where(po => po.FranchiseeId == franchiseeId
                    && po.StoreId == storeId
                    && po.Status == PurchaseOrderStatus.Submitted
                    && po.CreatedAt >= createdAfterUtc)
                .OrderByDescending(po => po.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(POEntity purchaseOrder)
        {
            await _context.PurchaseOrders.AddAsync(purchaseOrder);
            if (purchaseOrder.Items != null && purchaseOrder.Items.Any())
            {
                await _context.PurchaseOrderItems.AddRangeAsync(purchaseOrder.Items);
            }
        }

        public Task UpdateAsync(POEntity purchaseOrder)
        {
            var entry = _context.Entry(purchaseOrder);
            if (entry.State == EntityState.Detached)
            {
                _context.PurchaseOrders.Attach(purchaseOrder);
            }

            return Task.CompletedTask;
        }
    }
}

