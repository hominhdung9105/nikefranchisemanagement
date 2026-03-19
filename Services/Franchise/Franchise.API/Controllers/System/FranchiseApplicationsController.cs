using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchise/applications")]
    [ApiController]
    public class FranchiseApplicationsController : ControllerBase
    {
        private readonly IPublicFranchiseService _publicFranchiseService;

        public FranchiseApplicationsController(IPublicFranchiseService publicFranchiseService)
        {
            _publicFranchiseService = publicFranchiseService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFranchiseApplicationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _publicFranchiseService.CreateApplicationAsync(request);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("Email already exists", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(result);
                }

                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}


