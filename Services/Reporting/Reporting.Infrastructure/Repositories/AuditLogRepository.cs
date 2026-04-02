using Microsoft.EntityFrameworkCore;
using Reporting.Application.Common.Interfaces.Repositories;
using Reporting.Domain.Entities;
using Reporting.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Reporting.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ReportingDbContext _context;

        public AuditLogRepository(ReportingDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLog?> GetByIdAsync(Guid id)
        {
            return await _context.AuditLogs.FindAsync(id);
        }

        public async Task<IReadOnlyList<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs.AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<AuditLog> AddAsync(AuditLog entity)
        {
            await _context.AuditLogs.AddAsync(entity);
            return entity;
        }

        // Note: No Update or Delete methods - Append-only table

        public async Task<IReadOnlyList<AuditLog>> GetLogsByServiceNameAsync(string serviceName)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(a => a.ServiceName == serviceName)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<AuditLog>> GetLogsByUserIdAsync(Guid userId)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<AuditLog>> GetLogsByEntityAsync(string entityType, Guid entityId)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(a => a.EntityType == entityType && a.EntityId == entityId)
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<AuditLog>> GetLogsByActionAsync(string action)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(a => a.Action == action)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<AuditLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();
        }
    }
}


