using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchise/contracts")]
    [ApiController]
    // [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminContractController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;

        public AdminContractController(IAdminFranchiseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 2.5 — Tạo và gửi hợp đồng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var createdBy = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.CreateContractAsync(request, createdBy);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                if (result.Message.Contains("between"))
                    return BadRequest(result);
                return Conflict(result);
            }

            return CreatedAtAction(null, new { id = result.Data!.Id }, result);
        }
    }
}
