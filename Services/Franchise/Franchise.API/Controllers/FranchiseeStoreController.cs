using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/stores")]
    [ApiController]
    // [Authorize(Roles = "Franchisee")] // TODO: Enable when JWT auth is configured
    public class FranchiseeStoreController : ControllerBase
    {
        private readonly IFranchiseeService _service;

        public FranchiseeStoreController(IFranchiseeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 3.4 — Franchisee xem danh sách Store của mình
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStores(
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var filter = new StoreFilterDto
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetStoresAsync(franchiseeId, filter);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
