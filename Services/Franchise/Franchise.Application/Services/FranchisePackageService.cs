using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;

namespace Franchise.Application.Services
{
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

        private FranchisePackageDto MapToDto(FranchisePackage entity)
        {
            return new FranchisePackageDto
            {
                Id = entity.Id,
                Name = entity.Name,
                MinArea = entity.MinArea,
                MinCapital = entity.MinCapital,
                FranchiseFee = entity.FranchiseFee,
                RoyaltyRate = entity.RoyaltyRate,
                ContractDurationMonths = entity.ContractDurationMonths,
                AllowedRegions = entity.AllowedRegions
            };
        }
    }
}
