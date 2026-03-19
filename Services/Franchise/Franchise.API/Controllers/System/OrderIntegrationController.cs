using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class OrderIntegrationController : ControllerBase
    {
        private readonly IOrderRoyaltyIntegrationService _service;

        public OrderIntegrationController(IOrderRoyaltyIntegrationService service)
        {
            _service = service;
        }

        [HttpGet("franchisees/{franchiseeId:guid}/active-contract-rate")]
        public async Task<IActionResult> GetActiveContractRate(Guid franchiseeId)
        {
            var result = await _service.GetActiveContractRateAsync(franchiseeId);
            if (!result.Succeeded)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpPost("franchisees/royalty-transactions")]
        public async Task<IActionResult> CreateRoyaltyTransaction([FromBody] CreateRoyaltyTransactionRequest request)
        {
            var result = await _service.CreateRoyaltyTransactionAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}


