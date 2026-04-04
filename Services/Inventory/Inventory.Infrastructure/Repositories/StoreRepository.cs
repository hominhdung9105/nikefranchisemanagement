using Microsoft.EntityFrameworkCore;
using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Common.Dtos;
using Inventory.Application.Features.Common.Dtos;

namespace Inventory.Infrastructure.Repositories
{
    public class StoreRepository : IStoreRepository
    {
        private readonly InventoryDbContext _context;

        public StoreRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<Store?> GetByIdAsync(Guid id)
        {
            return await _context.Stores.FindAsync(id);
        }

        public async Task<IReadOnlyList<Store>> GetAllAsync()
        {
            return await _context.Stores
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Store> AddAsync(Store entity)
        {
            await _context.Stores.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(Store entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Store entity)
        {
            _context.Stores.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<IReadOnlyList<Store>> GetActiveStoresAsync()
        {
            return await _context.Stores
                .AsNoTracking()
                .Where(s => s.Status == StoreStatus.Operational)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Store?> GetStoreWithInventoriesAsync(Guid id)
        {
            return await _context.Stores
                .Include(s => s.Inventories)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Stores
                .AnyAsync(s => s.Name == name);
        }

        public async Task<bool> ExistsByContractIdAsync(Guid contractId)
        {
            return await _context.Stores
                .AnyAsync(s => s.ContractId == contractId);
        }

        public async Task<IReadOnlyList<Store>> GetByFranchiseeIdAsync(Guid franchiseeId)
        {
            return await _context.Stores
                .AsNoTracking()
                .Where(s => s.FranchiseeId == franchiseeId)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Store>> GetByInspectorIdAsync(Guid inspectorId)
        {
            return await _context.Stores
                .AsNoTracking()
                .Where(s => s.AssignedInspectorId == inspectorId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountOperationalByFranchiseeAsync(Guid franchiseeId)
        {
            return await _context.Stores
                .CountAsync(s => s.FranchiseeId == franchiseeId && s.Status == StoreStatus.Operational);
        }

        public async Task<Dictionary<Guid, int>> CountOperationalByFranchiseesAsync(IReadOnlyCollection<Guid> franchiseeIds)
        {
            if (franchiseeIds.Count == 0)
            {
                return new Dictionary<Guid, int>();
            }

            return await _context.Stores
                .AsNoTracking()
                .Where(s => franchiseeIds.Contains(s.FranchiseeId)
                    && s.Status == StoreStatus.Operational)
                .GroupBy(s => s.FranchiseeId)
                .Select(g => new { FranchiseeId = g.Key, OperationalStores = g.Count() })
                .ToDictionaryAsync(x => x.FranchiseeId, x => x.OperationalStores);
        }

        public async Task<int> CountActiveStoresByInspectorAsync(Guid inspectorId)
        {
            return await _context.Stores
                .CountAsync(s => s.AssignedInspectorId == inspectorId && s.Status != StoreStatus.Closed);
        }

        public async Task<Dictionary<Guid, int>> CountActiveStoresByInspectorsAsync(IReadOnlyCollection<Guid> inspectorIds)
        {
            if (inspectorIds.Count == 0)
            {
                return new Dictionary<Guid, int>();
            }

            return await _context.Stores
                .AsNoTracking()
                .Where(s => s.AssignedInspectorId.HasValue
                    && inspectorIds.Contains(s.AssignedInspectorId.Value)
                    && s.Status != StoreStatus.Closed)
                .GroupBy(s => s.AssignedInspectorId!.Value)
                .Select(g => new { InspectorId = g.Key, ActiveStores = g.Count() })
                .ToDictionaryAsync(x => x.InspectorId, x => x.ActiveStores);
        }

        public async Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId)
        {
            return await _context.Stores
                .AnyAsync(s => s.Id == storeId && s.FranchiseeId == franchiseeId);
        }

        public async Task<bool> ValidateStoreAssignmentAsync(Guid storeId, Guid inspectorId)
        {
            return await _context.Stores
                .AnyAsync(s => s.Id == storeId && s.AssignedInspectorId == inspectorId);
        }

        public async Task<Store?> GetStoreWithStatusAsync(Guid storeId)
        {
            return await _context.Stores
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == storeId);
        }

        public async Task<PagedResult<Store>> SearchStoresAsync(AdminStoreSearchRequest request)
        {
            var query = _context.Stores.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchPattern = $"%{request.SearchTerm.Trim()}%";
                query = query.Where(s =>
                    EF.Functions.Like(s.Name, searchPattern) ||
                    EF.Functions.Like(s.AddressLine, searchPattern) ||
                    EF.Functions.Like(s.City, searchPattern));
            }

            if (request.Status.HasValue)
            {
                query = query.Where(s => s.Status == request.Status.Value);
            }

            if (request.FranchiseeId.HasValue)
            {
                query = query.Where(s => s.FranchiseeId == request.FranchiseeId.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PagedResult<Store>
            {
                Items = items,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
    }
}
