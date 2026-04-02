using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Infrastructure.Services;

public class OrderRoyaltyIntegrationService : IOrderRoyaltyIntegrationService
{
    private readonly IFranchiseContractRepository _contractRepository;
    private readonly IRoyaltyTransactionRepository _royaltyTransactionRepository;

    public OrderRoyaltyIntegrationService(
        IFranchiseContractRepository contractRepository,
        IRoyaltyTransactionRepository royaltyTransactionRepository)
    {
        _contractRepository = contractRepository;
        _royaltyTransactionRepository = royaltyTransactionRepository;
    }

    public async Task<ApiResponse<ActiveContractRateResponse>> GetActiveContractRateAsync(Guid franchiseeId)
    {
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        var contract = await _contractRepository.GetActiveContractByFranchiseeIdAsync(franchiseeId, DateTime.UtcNow);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        return ApiResponse<ActiveContractRateResponse>.Success(new ActiveContractRateResponse
        {
            FranchiseeId = franchiseeId,
            ContractId = contract.Id,
            RoyaltyRate = contract.RoyaltyRate
        });
    }

    public async Task<ApiResponse<CreateRoyaltyTransactionResponse>> CreateRoyaltyTransactionAsync(CreateRoyaltyTransactionRequest request)
    {
        if (request.FranchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        if (request.ReferenceId == Guid.Empty)
            throw new ApiException(ResponseError.ReferenceIdRequired);

        if (string.IsNullOrWhiteSpace(request.Period))
            throw new ApiException(ResponseError.PeriodRequired);

        if (request.RoyaltyFee <= 0)
            throw new ApiException(ResponseError.RoyaltyFeeMustBePositive);

        var existingTransaction = await _royaltyTransactionRepository.GetByOrderIdAsync(request.ReferenceId);
        if (existingTransaction != null)
        {
            return ApiResponse<CreateRoyaltyTransactionResponse>.Success(new CreateRoyaltyTransactionResponse
            {
                Id = existingTransaction.Id,
                FranchiseeId = existingTransaction.FranchiseeId,
                ContractId = existingTransaction.ContractId,
                OrderId = existingTransaction.OrderId,
                RoyaltyRate = existingTransaction.RoyaltyRate,
                RoyaltyAmount = existingTransaction.RoyaltyAmount,
                Period = existingTransaction.Period,
                CreatedAt = existingTransaction.CreatedAt
            });
        }

        var contract = await _contractRepository.GetActiveContractByFranchiseeIdAsync(request.FranchiseeId, DateTime.UtcNow);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        var orderAmount = contract.RoyaltyRate > 0
            ? decimal.Round(request.RoyaltyFee * 100m / contract.RoyaltyRate, 2)
            : 0m;

        var transaction = new RoyaltyTransaction
        {
            FranchiseeId = request.FranchiseeId,
            ContractId = contract.Id,
            OrderId = request.ReferenceId,
            OrderAmount = orderAmount,
            RoyaltyRate = contract.RoyaltyRate,
            RoyaltyAmount = request.RoyaltyFee,
            Period = request.Period.Trim()
        };

        await _royaltyTransactionRepository.CreateRoyaltyTransactionAsync(transaction);

        return ApiResponse<CreateRoyaltyTransactionResponse>.Success(new CreateRoyaltyTransactionResponse
        {
            Id = transaction.Id,
            FranchiseeId = transaction.FranchiseeId,
            ContractId = transaction.ContractId,
            OrderId = transaction.OrderId,
            RoyaltyRate = transaction.RoyaltyRate,
            RoyaltyAmount = transaction.RoyaltyAmount,
            Period = transaction.Period,
            CreatedAt = transaction.CreatedAt
        });
    }
}
