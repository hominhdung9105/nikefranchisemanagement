using Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;
using Franchise.Application.Features.AdminFranchise.Commands.CreateContract;
using Franchise.Application.Features.AdminFranchise.Commands.SendContract;
using Franchise.Application.Features.AdminFranchise.Commands.TerminateContract;
using Franchise.Application.Features.AdminFranchise.Queries.GetContracts;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;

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

        [HttpGet]
        public async Task<IActionResult> GetContracts([FromQuery] ContractFilterDto filter)
            => Ok(await _mediator.Send(new GetAdminContractsQuery(filter)));

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetContractById(Guid id)
            => Ok(await _mediator.Send(new GetAdminContractByIdQuery(id)));

        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractRequest request)
        {
            var result = await _mediator.Send(new CreateContractCommand(request, User.GetUserId()));
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPatch("{id}/send")]
        public async Task<IActionResult> SendContract(Guid id)
            => Ok(await _mediator.Send(new SendContractCommand(id)));

        [HttpPatch("{id}/admin-sign")]
        public async Task<IActionResult> AdminSignContract(Guid id, [FromBody] AdminSignContractRequest request)
            => Ok(await _mediator.Send(new AdminSignContractCommand(id, User.GetUserId(), request)));

        [HttpPatch("{id}/terminate")]
        public async Task<IActionResult> TerminateContract(Guid id)
            => Ok(await _mediator.Send(new TerminateContractCommand(id, User.GetUserId())));

        [HttpGet("{id}/download-pdf")]
        public async Task<IActionResult> DownloadContractPdf(Guid id)
        {
            var pdfBytes = await _pdfService.GenerateContractPdfAsync(id);
            var fileName = $"contract_{id}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}

