using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;

namespace Franchise.Application.Services
{
    public class OrderRoyaltyIntegrationService : IOrderRoyaltyIntegrationService
    {
        private readonly IFranchiseContractRepository _contractRepository;
        private readonly IRoyaltyTransactionRepository _royaltyRepository;

        public OrderRoyaltyIntegrationService(
            IFranchiseContractRepository contractRepository,
            IRoyaltyTransactionRepository royaltyRepository)
        {
            _contractRepository = contractRepository;
            _royaltyRepository = royaltyRepository;
        }

        public async Task<ApiResponse<ActiveContractRateResponse>> GetActiveContractRateAsync(Guid franchiseeId)
        {
            if (franchiseeId == Guid.Empty)
            {
                return ApiResponse<ActiveContractRateResponse>.Fail("franchiseeId is required");
            }

            var contract = await _contractRepository.GetActiveContractByFranchiseeIdAsync(franchiseeId, DateTime.UtcNow);
            if (contract == null)
            {
                return ApiResponse<ActiveContractRateResponse>.Fail("Active contract not found for franchisee");
            }

            var response = new ActiveContractRateResponse
            {
                FranchiseeId = franchiseeId,
                ContractId = contract.Id,
                RoyaltyRate = contract.RoyaltyRate
            };

            return ApiResponse<ActiveContractRateResponse>.Success(response);
        }

        public async Task<ApiResponse<CreateRoyaltyTransactionResponse>> CreateRoyaltyTransactionAsync(CreateRoyaltyTransactionRequest request)
        {
            if (request.FranchiseeId == Guid.Empty)
            {
                return ApiResponse<CreateRoyaltyTransactionResponse>.Fail("FranchiseeId is required");
            }

            if (request.ReferenceId == Guid.Empty)
            {
                return ApiResponse<CreateRoyaltyTransactionResponse>.Fail("ReferenceId is required");
            }

            if (request.RoyaltyFee < 0)
            {
                return ApiResponse<CreateRoyaltyTransactionResponse>.Fail("RoyaltyFee must be >= 0");
            }

            if (string.IsNullOrWhiteSpace(request.Period))
            {
                return ApiResponse<CreateRoyaltyTransactionResponse>.Fail("Period is required");
            }

            var contract = await _contractRepository.GetActiveContractByFranchiseeIdAsync(request.FranchiseeId, DateTime.UtcNow);
            if (contract == null)
            {
                return ApiResponse<CreateRoyaltyTransactionResponse>.Fail("Active contract not found for franchisee");
            }

            var orderAmount = contract.RoyaltyRate > 0
                ? decimal.Round(request.RoyaltyFee * 100m / contract.RoyaltyRate, 2)
                : 0m;

            var transaction = new RoyaltyTransaction
            {
                Id = Guid.NewGuid(),
                FranchiseeId = request.FranchiseeId,
                ContractId = contract.Id,
                OrderId = request.ReferenceId,
                OrderAmount = orderAmount,
                RoyaltyRate = contract.RoyaltyRate,
                RoyaltyAmount = request.RoyaltyFee,
                Period = request.Period,
                CreatedAt = DateTime.UtcNow
            };

            await _royaltyRepository.CreateRoyaltyTransactionAsync(transaction);

            var response = new CreateRoyaltyTransactionResponse
            {
                Id = transaction.Id,
                FranchiseeId = transaction.FranchiseeId,
                ContractId = transaction.ContractId,
                OrderId = transaction.OrderId,
                RoyaltyRate = transaction.RoyaltyRate,
                RoyaltyAmount = transaction.RoyaltyAmount,
                Period = transaction.Period,
                CreatedAt = transaction.CreatedAt
            };

            return ApiResponse<CreateRoyaltyTransactionResponse>.Success(response, "Royalty transaction created");
        }
    }
}
