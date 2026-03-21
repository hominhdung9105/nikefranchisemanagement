using Reporting.Application.Features.Common.Dtos;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IAdminDashboardService
{
    /// <summary>Lấy dashboard tổng hợp cho Admin: tổng royalty/fee thu được, breakdown theo từng franchisee.</summary>
    Task<AdminDashboardDto> GetDashboardAsync();
}
