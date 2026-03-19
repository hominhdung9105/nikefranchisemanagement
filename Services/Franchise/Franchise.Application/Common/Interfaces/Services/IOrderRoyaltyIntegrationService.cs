using Franchise.Application.Common;
using Franchise.Application.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IOrderRoyaltyIntegrationService
    {
        Task<ApiResponse<ActiveContractRateResponse>> GetActiveContractRateAsync(Guid franchiseeId);
        Task<ApiResponse<CreateRoyaltyTransactionResponse>> CreateRoyaltyTransactionAsync(CreateRoyaltyTransactionRequest request);
    }
}
