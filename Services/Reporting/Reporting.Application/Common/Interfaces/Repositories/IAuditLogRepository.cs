using Reporting.Domain.Entities;

namespace Reporting.Application.Common.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task<AuditLog?>                    GetByIdAsync(Guid id);
    Task<IReadOnlyList<AuditLog>>      GetAllAsync();
    Task<AuditLog>                     AddAsync(AuditLog entity);
    Task<IReadOnlyList<AuditLog>>      GetLogsByServiceNameAsync(string serviceName);
    Task<IReadOnlyList<AuditLog>>      GetLogsByUserIdAsync(Guid userId);
    Task<IReadOnlyList<AuditLog>>      GetLogsByEntityAsync(string entityType, Guid entityId);
    Task<IReadOnlyList<AuditLog>>      GetLogsByActionAsync(string action);
    Task<IReadOnlyList<AuditLog>>      GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
}
