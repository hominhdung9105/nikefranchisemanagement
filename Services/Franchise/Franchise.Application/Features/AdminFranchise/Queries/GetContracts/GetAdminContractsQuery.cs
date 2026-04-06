using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetContracts;

public class GetAdminContractsQuery : IRequest<ApiResponse<PagedResult<AdminContractListItemResponse>>>
{
    public ContractFilterDto Filter { get; set; } = new();

    public GetAdminContractsQuery(ContractFilterDto filter)
    {
        Filter = filter;
    }
}

public class GetAdminContractsQueryHandler : IRequestHandler<GetAdminContractsQuery, ApiResponse<PagedResult<AdminContractListItemResponse>>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public GetAdminContractsQueryHandler(IFranchiseContractRepository contractRepo)
        => _contractRepo = contractRepo;

    public async Task<ApiResponse<PagedResult<AdminContractListItemResponse>>> Handle(GetAdminContractsQuery request, CancellationToken cancellationToken)
    {
        var contracts = await _contractRepo.GetContractsAsync();
        IEnumerable<Franchise.Domain.Entities.FranchiseContract> query = contracts;

        if (!string.IsNullOrWhiteSpace(request.Filter.Status))
            query = query.Where(c => c.Status.ToString().Equals(request.Filter.Status, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(request.Filter.Search))
        {
            var search = request.Filter.Search.Trim();
            query = query.Where(c =>
                c.Code.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (c.Franchisee != null && c.Franchisee.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                || (c.Franchisee != null && c.Franchisee.Email.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        var projected = query.Select(contract => new AdminContractListItemResponse
        {
            Id = contract.Id,
            Code = contract.Code,
            FranchiseeId = contract.FranchiseeId,
            FranchiseeName = contract.Franchisee?.FullName ?? string.Empty,
            FranchiseeEmail = contract.Franchisee?.Email ?? string.Empty,
            PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
            RoyaltyRate = contract.RoyaltyRate,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Region = contract.Region,
            Status = contract.Status.ToString(),
            CreatedAt = contract.CreatedAt
        });

        var paged = projected.ToPagedResult(request.Filter.Page, request.Filter.PageSize);
        return ApiResponse<PagedResult<AdminContractListItemResponse>>.Success(paged);
    }
}

public class GetAdminContractByIdQuery : IRequest<ApiResponse<AdminContractDetailResponse>>
{
    public Guid Id { get; set; }

    public GetAdminContractByIdQuery(Guid id)
    {
        Id = id;
    }
}

public class GetAdminContractByIdQueryHandler : IRequestHandler<GetAdminContractByIdQuery, ApiResponse<AdminContractDetailResponse>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public GetAdminContractByIdQueryHandler(IFranchiseContractRepository contractRepo)
        => _contractRepo = contractRepo;

    public async Task<ApiResponse<AdminContractDetailResponse>> Handle(GetAdminContractByIdQuery request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.Id);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        var response = new AdminContractDetailResponse
        {
            Id = contract.Id,
            Code = contract.Code,
            FranchiseeId = contract.FranchiseeId,
            FranchiseeName = contract.Franchisee?.FullName ?? string.Empty,
            FranchiseeEmail = contract.Franchisee?.Email ?? string.Empty,
            PackageName = contract.PackageSelection?.Package?.Name ?? string.Empty,
            RoyaltyRate = contract.RoyaltyRate,
            DurationMonths = contract.DurationMonths,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Region = contract.Region,
            Status = contract.Status.ToString(),
            ContractFileUrl = contract.ContractFileUrl,
            SignedContractFileUrl = contract.SignedContractFileUrl,
            RejectReason = contract.RejectReason,
            FranchiseeSignedAt = contract.FranchiseeSignedAt,
            AdminSignedAt = contract.AdminSignedAt,
            CreatedAt = contract.CreatedAt,
            UpdatedAt = contract.UpdatedAt
        };

        return ApiResponse<AdminContractDetailResponse>.Success(response);
    }
}
