using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/contracts")]
    [ApiController]
    // [Authorize(Roles = "Franchisee")] // TODO: Enable when JWT auth is configured
    public class FranchiseeContractController : ControllerBase
    {
        private readonly IFranchiseeService _service;

        public FranchiseeContractController(IFranchiseeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 3.1 — Franchisee ký hợp đồng số
        /// </summary>
        [HttpPatch("{id}/sign")]
        public async Task<IActionResult> SignContract(Guid id, [FromBody] SignContractRequest request)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.SignContractAsync(id, request, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs"))
                    return Forbid();
                if (result.Message.Contains("status"))
                    return Conflict(result);
                if (result.Message.Contains("signature"))
                    return BadRequest(result);
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.2 — Franchisee từ chối hợp đồng
        /// </summary>
        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectContract(Guid id, [FromBody] RejectContractRequest request)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.RejectContractAsync(id, request, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs"))
                    return Forbid();
                if (result.Message.Contains("status"))
                    return Conflict(result);
                if (result.Message.Contains("reason"))
                    return BadRequest(result);
                return BadRequest(result);
            }

            return Ok(result);
        }
        /// Task 3.3 — Franchisee Dashboard thống kê
        /// </summary>
        [HttpGet("~/api/franchisee/dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.GetDashboardAsync(franchiseeId);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.9 — Franchisee xem hợp đồng (list)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetContracts(
            [FromQuery] string? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var filter = new ContractFilterDto
            {
                Status = status,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetContractsAsync(franchiseeId, filter);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.9 — Franchisee xem hợp đồng (detail)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContractById(Guid id)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.GetContractByIdAsync(id, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs"))
                    return Forbid();
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Lấy contractFileUrl theo ContractId
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{id}/file-url")]
        public async Task<IActionResult> GetContractFileUrlById(Guid id)
        {
            var result = await _service.GetContractFileUrlByIdAsync(id);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
