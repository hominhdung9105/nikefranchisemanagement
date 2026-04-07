using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shared.Common.Dtos;

namespace Franchise.Infrastructure.Repositories
{
    public class FranchiseeRepository : IFranchiseeRepository
    {
        private readonly FranchiseDbContext _context;

        public FranchiseeRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task CreateFranchiseeAsync(Franchisee franchisee)
        {
            await _context.Franchisees.AddAsync(franchisee);
            await _context.SaveChangesAsync();
        }

        public async Task<Franchisee?> GetFranchiseeByIdAsync(Guid id)
        {
            return await _context.Franchisees
                .Include(x => x.Contracts)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PagedResult<Franchisee>> GetFranchiseesAsync(FranchiseeFilterDto filter)
        {
            var query = _context.Franchisees
                .Include(x => x.Contracts)
                .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(x => x.Status == filter.Status.Value);

            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(x =>
                    x.FullName.Contains(filter.Search) ||
                    x.Email.Contains(filter.Search));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<Franchisee>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<List<Franchisee>> GetAllFranchiseesAsync()
        {
            return await _context.Franchisees
                .Include(x => x.Contracts)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountByStatusAsync(FranchiseeStatus status)
        {
            return await _context.Franchisees
                .CountAsync(x => x.Status == status);
        }

        public async Task<bool> UpdateUserIdAsync(Guid franchiseeId, Guid userId)
        {
            var franchisee = await _context.Franchisees.FindAsync(franchiseeId);
            if (franchisee == null) return false;

            franchisee.UserId = userId;
            franchisee.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(Guid franchiseeId, FranchiseeStatus status)
        {
            var franchisee = await _context.Franchisees.FindAsync(franchiseeId);
            if (franchisee == null) return false;

            franchisee.Status = status;
            franchisee.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
