using Reporting.Application.Features.Common.Dtos;
using Shared.Common;

namespace Reporting.Application.Common.Interfaces.Services;

public interface IAdminDashboardService
{
    /// <summary>Lấy dashboard tổng hợp cho Admin: tổng royalty/fee thu được, breakdown theo từng franchisee.</summary>
    Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(int monthsBack);
}
