using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;

namespace Franchise.Infrastructure.Services;

public class FranchisePackageService : IFranchisePackageService
{
    private readonly IFranchisePackageRepository _repository;

    public FranchisePackageService(IFranchisePackageRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<FranchisePackageDto>> GetActivePackagesAsync()
    {
        var packages = await _repository.GetActivePackagesAsync();
        return packages.Select(MapToDto);
    }

    public async Task<IEnumerable<FranchisePackageDto>> GetEligiblePackagesAsync(decimal expectedCapital)
    {
        var packages = await _repository.GetActivePackagesAsync();
        return packages.Select(p => 
        {
            var dto = MapToDto(p);
            dto.IsEligible = p.MinCapital <= expectedCapital;
            return dto;
        });
    }

    private static FranchisePackageDto MapToDto(FranchisePackage entity) => new()
    {
        Id                     = entity.Id,
        Name                   = entity.Name,
        MinArea                = entity.MinArea,
        MinCapital             = entity.MinCapital,
        FranchiseFee           = entity.FranchiseFee,
        RoyaltyRate            = entity.RoyaltyRate,
        ContractDurationMonths = entity.ContractDurationMonths,
        AllowedRegions         = entity.AllowedRegions
    };
}
