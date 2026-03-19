using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Franchise.Application.Features.AdminFranchise.Commands.CreateContract;
using Franchise.Application.Features.AdminFranchise.Commands.SendContract;
using Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchise/contracts")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminContractController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPdfGeneratorService _pdfService;

        public AdminContractController(IMediator mediator, IPdfGeneratorService pdfService)
        {
            _mediator = mediator;
            _pdfService = pdfService;
        }

        /// <summary>
        /// Tạo hợp đồng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
        {
            var createdBy = User.GetUserId();

            var result = await _mediator.Send(new CreateContractCommand(request, createdBy));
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

        /// <summary>
        /// Gửi hợp đồng cho Franchisee ký
        /// </summary>
        [HttpPatch("{id}/send")]
        public async Task<IActionResult> SendContract(Guid id)
        {
            var result = await _mediator.Send(new SendContractCommand(id));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Admin ký hợp đồng (FullySigned)
        /// </summary>
        [HttpPatch("{id}/admin-sign")]
        public async Task<IActionResult> AdminSignContract(Guid id, [FromBody] AdminSignContractRequest request)
        {
            var adminId = User.GetUserId();

            var result = await _mediator.Send(new AdminSignContractCommand(id, adminId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                if (result.Message.Contains("required"))
                    return BadRequest(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Download PDF hợp đồng
        /// </summary>
        [HttpGet("{id}/download-pdf")]
        public async Task<IActionResult> DownloadContractPdf(Guid id)
        {
            try
            {
                var pdfBytes = await _pdfService.GenerateContractPdfAsync(id);
                var fileName = $"contract_{id}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
