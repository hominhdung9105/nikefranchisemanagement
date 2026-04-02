using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetQuarterlyRevenueShare;

public record GetQuarterlyRevenueShareQuery(int? Year = null) : IRequest<List<QuarterlyRevenueShareItemDto>>;

public class GetQuarterlyRevenueShareQueryHandler
    : IRequestHandler<GetQuarterlyRevenueShareQuery, List<QuarterlyRevenueShareItemDto>>
{
    private readonly IFranchiseeRepository _franchiseeRepository;
    private readonly IRoyaltyTransactionRepository _royaltyTransactionRepository;

    public GetQuarterlyRevenueShareQueryHandler(
        IFranchiseeRepository franchiseeRepository,
        IRoyaltyTransactionRepository royaltyTransactionRepository)
    {
        _franchiseeRepository = franchiseeRepository;
        _royaltyTransactionRepository = royaltyTransactionRepository;
    }

    public async Task<List<QuarterlyRevenueShareItemDto>> Handle(
        GetQuarterlyRevenueShareQuery request,
        CancellationToken cancellationToken)
    {
        var franchisees = await _franchiseeRepository.GetAllFranchiseesAsync();
        var franchiseeLookup = franchisees.ToDictionary(f => f.Id, f => f.FullName);

        var aggregates = await _royaltyTransactionRepository.GetQuarterlyRevenueShareAggregatesAsync(request.Year);

        return aggregates
            .Select(item =>
            {
                var franchiseeName = franchiseeLookup.GetValueOrDefault(item.FranchiseeId, "Unknown Franchisee");
                return new QuarterlyRevenueShareItemDto
                {
                    Id = $"{item.FranchiseeId:N}-Q{item.QuarterNumber}-{item.Year}",
                    StoreId = item.FranchiseeId,
                    StoreName = franchiseeName,
                    FranchiseeName = franchiseeName,
                    Year = item.Year,
                    QuarterNumber = item.QuarterNumber,
                    Quarter = $"Q{item.QuarterNumber} {item.Year}",
                    TotalRevenue = item.TotalRevenue,
                    NegotiatedRate = item.NegotiatedRate,
                    AdminRevenue = item.AdminRevenue
                };
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.QuarterNumber)
            .ThenBy(x => x.StoreName)
            .ToList();
    }
}
