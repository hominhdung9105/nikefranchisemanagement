using Reporting.Application.DTOs;

namespace Reporting.Application.Interface.Services
{
    public interface IFranchiseeDashboardService
    {
        /// <summary>
        /// Lấy dashboard tổng hợp cho Franchisee:
        /// doanh thu bán hàng, royalty đã trả, low-stock summary.
        /// </summary>
        Task<FranchiseeDashboardDto> GetDashboardAsync(Guid franchiseeId);
    }
}
