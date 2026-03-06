using Franchise.Application.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shared.Common.Dtos;

namespace Franchise.Infrastructure.Repositories
{
    public class FranchiseApplicationRepository : IFranchiseApplicationRepository
    {
        private readonly FranchiseDbContext _context;

        public FranchiseApplicationRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<FranchiseApplication>> GetApplicationsAsync(ApplicationFilterDto filter)
        {
            var query = _context.FranchiseApplications.AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(x => x.Status == filter.Status.Value);

            if (!string.IsNullOrWhiteSpace(filter.Region))
                query = query.Where(x => x.PreferredRegion.Contains(filter.Region));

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

            return new PagedResult<FranchiseApplication>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<FranchiseApplication?> GetApplicationByIdAsync(Guid id)
        {
            return await _context.FranchiseApplications.FindAsync(id);
        }

        public async Task<FranchiseApplication?> GetApplicationByCodeAsync(string code)
        {
            return await _context.FranchiseApplications
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.FranchiseApplications
                .AnyAsync(x => x.Email == email);
        }

        public async Task CreateApplicationAsync(FranchiseApplication application)
        {
            await _context.FranchiseApplications.AddAsync(application);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateApplicationStatusAsync(Guid id, ApplicationStatus status, Guid reviewedBy, string? rejectReason = null)
        {
            var application = await _context.FranchiseApplications.FindAsync(id);
            if (application == null) return;

            application.Status = status;
            application.ReviewedBy = reviewedBy;
            application.ReviewedAt = DateTime.UtcNow;
            application.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(rejectReason))
                application.RejectReason = rejectReason;

            await _context.SaveChangesAsync();
        }

        public async Task<int> CountByStatusAsync(ApplicationStatus status)
        {
            return await _context.FranchiseApplications
                .CountAsync(x => x.Status == status);
        }

        public async Task<int> GetNextSequenceAsync(int year)
        {
            var prefix = $"FA-{year}-";
            var lastCode = await _context.FranchiseApplications
                .Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();

            if (lastCode == null) return 1;

            var seqStr = lastCode.Substring(prefix.Length);
            return int.TryParse(seqStr, out var seq) ? seq + 1 : 1;
        }
    }
}
