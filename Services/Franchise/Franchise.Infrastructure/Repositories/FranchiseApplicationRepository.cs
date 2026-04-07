using Franchise.Application.Features.Common.Dtos;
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
                .AnyAsync(x =>
                    x.Email == email &&
                    x.Status != ApplicationStatus.Contracted &&
                    x.Status != ApplicationStatus.RejectedApplication);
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

        public async Task<PagedResult<FranchiseApplication>> GetUnassignedApplicationsAsync(ApplicationPoolFilterDto filter)
        {
            var query = _context.FranchiseApplications
                .AsNoTracking()
                .Where(x => x.Status == ApplicationStatus.ApprovedApplication && x.AssignedConsultantId == null);

            if (!string.IsNullOrWhiteSpace(filter.Region))
            {
                query = query.Where(x => x.PreferredRegion.Contains(filter.Region));
            }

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

        public async Task<bool> TryAssignConsultantAsync(Guid applicationId, Guid consultantId, DateTime assignedAt)
        {
            var affected = await _context.FranchiseApplications
                .Where(x =>
                    x.Id == applicationId &&
                    x.Status == ApplicationStatus.ApprovedApplication &&
                    x.AssignedConsultantId == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.AssignedConsultantId, consultantId)
                    .SetProperty(a => a.AssignedAt, assignedAt)
                    .SetProperty(a => a.Status, ApplicationStatus.Assigned)
                    .SetProperty(a => a.UpdatedAt, assignedAt));

            return affected > 0;
        }
        public async Task<int> GetConsultantActiveApplicationsCountAsync(Guid consultantId)
        {
            var activeStatuses = new[] { 
                ApplicationStatus.Assigned, 
                ApplicationStatus.AppointmentScheduled, 
                ApplicationStatus.SurveySubmitted, 
                ApplicationStatus.SurveyApproved, 
                ApplicationStatus.SurveyRejected, 
                ApplicationStatus.PackageSelected, 
                ApplicationStatus.ContractDrafting 
            };

            return await _context.FranchiseApplications
                .CountAsync(x => x.AssignedConsultantId == consultantId && activeStatuses.Contains(x.Status));
        }

        public async Task<Dictionary<Guid, int>> GetConsultantActiveApplicationsCountMapAsync(IReadOnlyCollection<Guid> consultantIds)
        {
            if (consultantIds.Count == 0)
            {
                return new Dictionary<Guid, int>();
            }

            var activeStatuses = new[]
            {
                ApplicationStatus.Assigned,
                ApplicationStatus.AppointmentScheduled,
                ApplicationStatus.SurveySubmitted,
                ApplicationStatus.SurveyApproved,
                ApplicationStatus.SurveyRejected,
                ApplicationStatus.PackageSelected,
                ApplicationStatus.ContractDrafting
            };

            return await _context.FranchiseApplications
                .AsNoTracking()
                .Where(x => x.AssignedConsultantId.HasValue
                    && consultantIds.Contains(x.AssignedConsultantId.Value)
                    && activeStatuses.Contains(x.Status))
                .GroupBy(x => x.AssignedConsultantId!.Value)
                .Select(g => new { ConsultantId = g.Key, ActiveCount = g.Count() })
                .ToDictionaryAsync(x => x.ConsultantId, x => x.ActiveCount);
        }

        public async Task CreateConsultationLogAsync(ConsultationLog log)
        {
            await _context.ConsultationLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateApplicationStatusAsync(Guid id, ApplicationStatus status)
        {
            var application = await _context.FranchiseApplications.FindAsync(id);
            if (application == null) return;

            application.Status = status;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<SiteInspection?> GetSiteInspectionByApplicationIdAsync(Guid applicationId)
        {
            return await _context.SiteInspections
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationId == applicationId);
        }

        public async Task CreateSiteInspectionAsync(SiteInspection inspection)
        {
            await _context.SiteInspections.AddAsync(inspection);
            await _context.SaveChangesAsync();
        }

        public async Task<FranchisePackage?> GetPackageByIdAsync(Guid packageId)
        {
            return await _context.FranchisePackages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == packageId);
        }

        public async Task CreatePackageSelectionAsync(PackageSelection selection)
        {
            await _context.PackageSelections.AddAsync(selection);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<FranchiseApplication>> GetApplicationsByConsultantIdAsync(Guid consultantId, ApplicationFilterDto filter)
        {
            var query = _context.FranchiseApplications
                .AsNoTracking()
                .Where(x => x.AssignedConsultantId == consultantId);

            if (filter.Status.HasValue)
                query = query.Where(x => x.Status == filter.Status.Value);

            if (!string.IsNullOrWhiteSpace(filter.Region))
                query = query.Where(x => x.PreferredRegion.Contains(filter.Region));

            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(x => x.Code.Contains(filter.Search) || x.FullName.Contains(filter.Search));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.AssignedAt)
                .ThenByDescending(x => x.CreatedAt)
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

        public async Task<FranchiseApplication?> GetApplicationDetailsAsync(Guid applicationId)
        {
            return await _context.FranchiseApplications
                .AsNoTracking()
                .Include(x => x.Franchisee)
                .Include(x => x.ConsultationLogs)
                .Include(x => x.SiteInspection)
                .Include(x => x.PackageSelection)
                    .ThenInclude(ps => ps != null ? ps.Package : null)
                .FirstOrDefaultAsync(x => x.Id == applicationId);
        }
    }
}

