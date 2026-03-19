using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shared.Common.Dtos;

namespace Franchise.Infrastructure.Repositories
{
    public class SiteInspectionRepository : ISiteInspectionRepository
    {
        private readonly FranchiseDbContext _context;

        public SiteInspectionRepository(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<SiteInspection>> GetSiteInspectionsAsync(SiteInspectionFilterDto filter)
        {
            // Default to Pending if no status provided
            //var status = filter.Status ?? InspectionStatus.Pending;

            var query = _context.SiteInspections
                .Include(si => si.Application)
                //.Where(si => si.Status == status)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Region))
                query = query.Where(si => si.Region.Contains(filter.Region));

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(si =>
                    (si.Application != null && si.Application.Code.Contains(search)) ||
                    (si.Application != null && si.Application.FullName.Contains(search)) ||
                    si.Region.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(si => si.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<SiteInspection>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<SiteInspection?> GetByIdAsync(Guid id)
        {
            return await _context.SiteInspections
                .Include(si => si.Application)
                .FirstOrDefaultAsync(si => si.Id == id);
        }

        public async Task<SiteInspection?> GetByApplicationIdAsync(Guid applicationId)
        {
            return await _context.SiteInspections
                .Include(si => si.Application)
                .Where(si => si.ApplicationId == applicationId)
                .OrderByDescending(si => si.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateStatusAsync(Guid id, InspectionStatus status, Guid reviewedBy, string? adminReviewNote)
        {
            var inspection = await _context.SiteInspections.FindAsync(id);
            if (inspection == null) return;

            inspection.Status = status;
            inspection.ReviewedBy = reviewedBy;
            inspection.ReviewedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(adminReviewNote))
                inspection.AdminReviewNote = adminReviewNote;

            await _context.SaveChangesAsync();
        }
    }
}
