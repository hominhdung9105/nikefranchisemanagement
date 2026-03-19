using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Franchise.Application.Features.Franchisee.Commands.FranchiseeSignContract;
using Franchise.Application.Features.Franchisee.Commands.FranchiseeRejectContract;
using Franchise.Application.Features.Franchisee.Queries.GetFranchiseeContracts;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/contracts")]
    [ApiController]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseeContractController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FranchiseeContractController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Task 3.1 — Franchisee ký hợp đồng số
        /// </summary>
        [HttpPatch("{id}/sign")]
        public async Task<IActionResult> SignContract(Guid id, [FromBody] SignContractRequest request)
        {
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new FranchiseeSignContractCommand(id, franchiseeId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs")) return Forbid();
                if (result.Message.Contains("status")) return Conflict(result);
                if (result.Message.Contains("signature")) return BadRequest(result);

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
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new FranchiseeRejectContractCommand(id, franchiseeId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs")) return Forbid();
                if (result.Message.Contains("status")) return Conflict(result);
                if (result.Message.Contains("reason")) return BadRequest(result);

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
            var franchiseeId = User.GetUserId();

            var filter = new ContractFilterDto
            {
                Status = status,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetFranchiseeContractsQuery(franchiseeId, filter));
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
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new GetFranchiseeContractByIdQuery(id, franchiseeId));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs")) return Forbid();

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
            var result = await _mediator.Send(new GetFranchiseeContractFileUrlByIdQuery(id));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found")) return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
