using Reporting.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Reporting.Application.Interface.Repositories
{
    public interface IAuditLogRepository
    {
        Task<AuditLog?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<AuditLog>> GetAllAsync();
        Task<AuditLog> AddAsync(AuditLog entity);
        // Note: No Update or Delete - Append-only table
        Task<IReadOnlyList<AuditLog>> GetLogsByServiceNameAsync(string serviceName);
        Task<IReadOnlyList<AuditLog>> GetLogsByUserIdAsync(Guid userId);
        Task<IReadOnlyList<AuditLog>> GetLogsByEntityAsync(string entityType, Guid entityId);
        Task<IReadOnlyList<AuditLog>> GetLogsByActionAsync(string action);
        Task<IReadOnlyList<AuditLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
