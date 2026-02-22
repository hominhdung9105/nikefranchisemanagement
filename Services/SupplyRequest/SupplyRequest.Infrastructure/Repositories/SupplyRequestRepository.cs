using Microsoft.EntityFrameworkCore;
using SupplyRequest.Application.Interface.Repositories;
using SupplyRequest.Domain.Enums;
using SupplyRequest.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SupplyRequest.Infrastructure.Repositories
{
    public class SupplyRequestRepository : ISupplyRequestRepository
    {
        private readonly SupplyRequestDbContext _context;

        public SupplyRequestRepository(SupplyRequestDbContext context)
        {
            _context = context;
        }

        public async Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetByIdAsync(Guid id)
        {
            return await _context.SupplyRequests.FindAsync(id);
        }

        public async Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetAllAsync()
        {
            return await _context.SupplyRequests.ToListAsync();
        }

        public async Task<SupplyRequest.Domain.Entities.SupplyRequest> AddAsync(SupplyRequest.Domain.Entities.SupplyRequest entity)
        {
            await _context.SupplyRequests.AddAsync(entity);
            return entity;
        }

        public async Task UpdateAsync(SupplyRequest.Domain.Entities.SupplyRequest entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(SupplyRequest.Domain.Entities.SupplyRequest entity)
        {
            _context.SupplyRequests.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetByCodeAsync(string code)
        {
            return await _context.SupplyRequests
                .FirstOrDefaultAsync(r => r.Code == code);
        }

        public async Task<SupplyRequest.Domain.Entities.SupplyRequest?> GetRequestWithItemsAsync(Guid id)
        {
            return await _context.SupplyRequests
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByStoreIdAsync(Guid storeId)
        {
            return await _context.SupplyRequests
                .Where(r => r.StoreId == storeId)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByRequesterIdAsync(Guid requesterId)
        {
            return await _context.SupplyRequests
                .Where(r => r.RequesterId == requesterId)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<SupplyRequest.Domain.Entities.SupplyRequest>> GetRequestsByStatusAsync(SupplyRequestStatus status)
        {
            return await _context.SupplyRequests
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsByCodeAsync(string code)
        {
            return await _context.SupplyRequests.AnyAsync(r => r.Code == code);
        }
    }
}
