using Franchise.Application.Interface.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;
using Franchise.Application.Features.AdminFranchise.Commands.CreateContract;
using Franchise.Application.Features.AdminFranchise.Commands.SendContract;
using Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;
using Franchise.Application.Features.Common.Dtos;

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
            _mediator    = mediator;
            _pdfService  = pdfService;
        }

        /// <summary>Tạo hợp đồng</summary>
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
        {
            var result = await _mediator.Send(new CreateContractCommand(request, User.GetUserId()));
            return CreatedAtAction(null, new { id = result.Data!.Id }, result);
        }

        /// <summary>Gửi hợp đồng cho Franchisee ký</summary>
        [HttpPatch("{id}/send")]
        public async Task<IActionResult> SendContract(Guid id)
            => Ok(await _mediator.Send(new SendContractCommand(id)));

        /// <summary>Admin ký hợp đồng (FullySigned)</summary>
        [HttpPatch("{id}/admin-sign")]
        public async Task<IActionResult> AdminSignContract(Guid id, [FromBody] AdminSignContractRequest request)
            => Ok(await _mediator.Send(new AdminSignContractCommand(id, User.GetUserId(), request)));

        /// <summary>Download PDF hợp đồng</summary>
        [HttpGet("{id}/download-pdf")]
        public async Task<IActionResult> DownloadContractPdf(Guid id)
        {
            var pdfBytes = await _pdfService.GenerateContractPdfAsync(id);
            var fileName = $"contract_{id}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
