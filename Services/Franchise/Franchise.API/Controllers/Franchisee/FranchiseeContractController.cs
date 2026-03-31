using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Franchise.Application.Features.Franchisee.Commands.FranchiseeRejectContract;
using Franchise.Application.Features.Franchisee.Commands.UploadSignedContract;
using Franchise.Application.Features.Franchisee.Queries.GetFranchiseeContracts;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/contracts")]
    [ApiController]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseeContractController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FranchiseeContractController(IMediator mediator) => _mediator = mediator;

        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectContract(Guid id, [FromBody] RejectContractRequest request)
            => Ok(await _mediator.Send(new FranchiseeRejectContractCommand(id, User.GetFranchiseeId(), request)));

        [HttpPost("{id}/signed-pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadSignedPdf(Guid id, IFormFile file, [FromQuery] string token)
            => Ok(await _mediator.Send(new UploadSignedContractCommand(file, id, User.GetFranchiseeId(), token)));

        [HttpGet]
        public async Task<IActionResult> GetContracts([FromQuery] ContractFilterDto filter)
            => Ok(await _mediator.Send(new GetFranchiseeContractsQuery(User.GetFranchiseeId(), filter)));

        [HttpGet("signed")]
        public async Task<IActionResult> GetSignedContracts()
        {
            var filter = new ContractFilterDto { Status = "FullySigned", Page = 1, PageSize = 100 };
            return Ok(await _mediator.Send(new GetFranchiseeContractsQuery(User.GetFranchiseeId(), filter)));
        }

        [HttpGet("{id}/file-url")]
        public async Task<IActionResult> GetContractFileUrlById(Guid id)
            => Ok(await _mediator.Send(new GetFranchiseeContractFileUrlByIdQuery(id, User.GetFranchiseeId())));

        [HttpGet("{id}/signed-file-url")]
        public async Task<IActionResult> GetSignedContractFileUrlById(Guid id)
            => Ok(await _mediator.Send(new GetFranchiseeSignedContractFileUrlByIdQuery(id, User.GetFranchiseeId())));
    }
}
