using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Queries.GetFranchiseeContracts;

public class GetFranchiseeContractsQuery : IRequest<ApiResponse<PagedResult<FranchiseeContractResponse>>>
{
    public Guid FranchiseeId { get; set; }
    public ContractFilterDto Filter { get; set; } = new();

    public GetFranchiseeContractsQuery(Guid franchiseeId, ContractFilterDto filter)
    {
        FranchiseeId = franchiseeId;
        Filter = filter;
    }
}

public class GetFranchiseeContractsQueryHandler : IRequestHandler<GetFranchiseeContractsQuery, ApiResponse<PagedResult<FranchiseeContractResponse>>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public GetFranchiseeContractsQueryHandler(IFranchiseContractRepository contractRepo)
    {
        _contractRepo = contractRepo;
    }

    public async Task<ApiResponse<PagedResult<FranchiseeContractResponse>>> Handle(GetFranchiseeContractsQuery request, CancellationToken cancellationToken)
    {
        var contracts = await _contractRepo.GetContractsByFranchiseeIdAsync(request.FranchiseeId);

        IEnumerable<FranchiseContract> query = contracts;

        if (!string.IsNullOrWhiteSpace(request.Filter.Status))
        {
            query = query.Where(c => c.Status.ToString().Equals(request.Filter.Status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.Filter.Search))
        {
            var search = request.Filter.Search.Trim();
            query = query.Where(c => c.Code.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var projected = query.Select(contract => new FranchiseeContractResponse
        {
            Id = contract.Id,
            Code = contract.Code,
            PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
            RoyaltyRate = contract.RoyaltyRate,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Status = contract.Status.ToString()
        });

        var paged = ApplyPagination(projected, request.Filter.Page, request.Filter.PageSize);
        return ApiResponse<PagedResult<FranchiseeContractResponse>>.Success(paged);
    }

    private static PagedResult<T> ApplyPagination<T>(IEnumerable<T> source, int page, int pageSize)
    {
        var normalizedPage = page <= 0 ? 1 : page;
        var normalizedPageSize = pageSize <= 0 ? 20 : pageSize;

        var totalCount = source.Count();
        var items = source
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToList();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = normalizedPage,
            PageSize = normalizedPageSize
        };
    }
}

// GetContractByIdQuery
public class GetFranchiseeContractByIdQuery : IRequest<ApiResponse<FranchiseeContractResponse>>
{
    public Guid Id { get; set; }
    public Guid FranchiseeId { get; set; }

    public GetFranchiseeContractByIdQuery(Guid id, Guid franchiseeId)
    {
        Id = id;
        FranchiseeId = franchiseeId;
    }
}

public class GetFranchiseeContractByIdQueryHandler : IRequestHandler<GetFranchiseeContractByIdQuery, ApiResponse<FranchiseeContractResponse>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public GetFranchiseeContractByIdQueryHandler(IFranchiseContractRepository contractRepo)
    {
        _contractRepo = contractRepo;
    }

    public async Task<ApiResponse<FranchiseeContractResponse>> Handle(GetFranchiseeContractByIdQuery request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.Id);
        if (contract == null)
            return ApiResponse<FranchiseeContractResponse>.Fail("Contract not found");

        var response = new FranchiseeContractResponse
        {
            Id = contract.Id,
            Code = contract.Code,
            PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
            RoyaltyRate = contract.RoyaltyRate,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Status = contract.Status.ToString()
        };

        return ApiResponse<FranchiseeContractResponse>.Success(response);
    }
}

// GetContractFileUrlQuery
public class GetFranchiseeContractFileUrlByIdQuery : IRequest<ApiResponse<string>>
{
    public Guid Id { get; set; }

    public GetFranchiseeContractFileUrlByIdQuery(Guid id)
    {
        Id = id;
    }
}

public class GetFranchiseeContractFileUrlByIdQueryHandler : IRequestHandler<GetFranchiseeContractFileUrlByIdQuery, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public GetFranchiseeContractFileUrlByIdQueryHandler(IFranchiseContractRepository contractRepo)
    {
        _contractRepo = contractRepo;
    }

    public async Task<ApiResponse<string>> Handle(GetFranchiseeContractFileUrlByIdQuery request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.Id);
        if (contract == null)
            return ApiResponse<string>.Fail("Contract not found");

        if (string.IsNullOrWhiteSpace(contract.ContractFileUrl))
            return ApiResponse<string>.Fail("Contract file url not found");

        return ApiResponse<string>.Success(contract.ContractFileUrl);
    }
}
