using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Security;

namespace Franchise.API.Controllers
{
    [ApiController]
    [Route("api")]
    [InternalApiKey]
    public class OrderIntegrationController : ControllerBase
    {
        private readonly IOrderRoyaltyIntegrationService _service;

        public OrderIntegrationController(IOrderRoyaltyIntegrationService service)
        {
            _service = service;
        }

        [HttpGet("franchisees/{franchiseeId:guid}/active-contract-rate")]
        public async Task<IActionResult> GetActiveContractRate(Guid franchiseeId)
            => Ok(await _service.GetActiveContractRateAsync(franchiseeId));

        [HttpPost("franchisee/royalty-transactions")]
        [HttpPost("franchisees/royalty-transactions")]//TODO: xem lại làm gì ở đây
        public async Task<IActionResult> CreateRoyaltyTransaction([FromBody] CreateRoyaltyTransactionRequest request)
            => StatusCode(StatusCodes.Status201Created, await _service.CreateRoyaltyTransactionAsync(request));
    }
}


