using Microsoft.AspNetCore.Mvc;
using Franchise.Application.Interface.Services;
using Franchise.Application.Features.Common.Dtos;

namespace Franchise.API.Controllers
{
    [ApiController]
    [Route("api/franchise-packages")]
    public class FranchisePackagesController : ControllerBase
    {
        private readonly IFranchisePackageService _franchisePackageService;

        public FranchisePackagesController(IFranchisePackageService franchisePackageService)
        {
            _franchisePackageService = franchisePackageService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FranchisePackageDto>), 200)]
        public async Task<IActionResult> GetActivePackages()
        {
            var packages = await _franchisePackageService.GetActivePackagesAsync();
            return Ok(packages);
        }

        [HttpGet("eligible")]
        [ProducesResponseType(typeof(IEnumerable<FranchisePackageDto>), 200)]
        public async Task<IActionResult> GetEligiblePackages([FromQuery] decimal expectedCapital)
        {
            var packages = await _franchisePackageService.GetEligiblePackagesAsync(expectedCapital);
            return Ok(packages);
        }
    }
}


