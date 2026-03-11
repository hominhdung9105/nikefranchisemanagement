using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchise/contracts")]
    [ApiController]
     [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminContractController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;
        private readonly IPdfGeneratorService _pdfService;

        public AdminContractController(IAdminFranchiseService service, IPdfGeneratorService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        /// <summary>
        /// Task 2.4 — Tạo hợp đồng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var createdBy = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value); // Placeholder until auth is configured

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

        /// <summary>
        /// Task 2.5 — Gửi hợp đồng cho Franchisee ký
        /// </summary>
        [HttpPatch("{id}/send")]
        public async Task<IActionResult> SendContract(Guid id)
        {
            var result = await _service.SendContractAsync(id);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 2.6 — Admin ký hợp đồng (FullySigned)
        /// </summary>
        [HttpPatch("{id}/admin-sign")]
        public async Task<IActionResult> AdminSignContract(Guid id, [FromBody] AdminSignContractRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var adminId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.AdminSignContractAsync(id, adminId, request);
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
