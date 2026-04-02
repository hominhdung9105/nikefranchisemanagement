using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetRoyaltySummary;

public record GetRoyaltySummaryQuery() : IRequest<List<FranchiseeRoyaltySummaryItemDto>>;

public class GetRoyaltySummaryQueryHandler
    : IRequestHandler<GetRoyaltySummaryQuery, List<FranchiseeRoyaltySummaryItemDto>>
{
    private readonly IFranchiseeRepository _franchiseeRepository;
    private readonly IRoyaltyTransactionRepository _royaltyTransactionRepository;

    public GetRoyaltySummaryQueryHandler(
        IFranchiseeRepository franchiseeRepository,
        IRoyaltyTransactionRepository royaltyTransactionRepository)
    {
        _franchiseeRepository = franchiseeRepository;
        _royaltyTransactionRepository = royaltyTransactionRepository;
    }

    public async Task<List<FranchiseeRoyaltySummaryItemDto>> Handle(
        GetRoyaltySummaryQuery request,
        CancellationToken cancellationToken)
    {
        var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");
        var currentYearPrefix = DateTime.UtcNow.ToString("yyyy-");
        var aggregates = await _royaltyTransactionRepository.GetRoyaltySummaryAggregatesAsync(currentPeriod, currentYearPrefix);
        var aggregateMap = aggregates.ToDictionary(x => x.FranchiseeId);

        var franchisees = await _franchiseeRepository.GetAllFranchiseesAsync();

        return franchisees
            .Where(f => f.Status == FranchiseeStatus.Active)
            .Select(franchisee =>
            {
                aggregateMap.TryGetValue(franchisee.Id, out var aggregate);

                return new FranchiseeRoyaltySummaryItemDto
                {
                    FranchiseeId = franchisee.Id,
                    FranchiseeName = franchisee.FullName,
                    RoyaltyThisMonth = aggregate?.RoyaltyThisMonth ?? 0m,
                    RoyaltyThisYear = aggregate?.RoyaltyThisYear ?? 0m,
                    RoyaltyTotal = aggregate?.RoyaltyTotal ?? 0m,
                    LastPaymentDate = aggregate?.LastPaymentDate ?? DateTime.MinValue
                };
            })
            .OrderByDescending(x => x.RoyaltyTotal)
            .ToList();
    }
}
