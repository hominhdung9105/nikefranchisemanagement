using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Franchise.Application.Features.Franchisee.Commands.FranchiseeSignContract;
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

        /// <summary>Task 3.1 — Franchisee ký hợp đồng số</summary>
        [HttpPatch("{id}/sign")]
        public async Task<IActionResult> SignContract(Guid id, [FromBody] SignContractRequest request)
            => Ok(await _mediator.Send(new FranchiseeSignContractCommand(id, User.GetFranchiseeId(), request)));

        /// <summary>Task 3.2 — Franchisee từ chối hợp đồng</summary>
        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectContract(Guid id, [FromBody] RejectContractRequest request)
            => Ok(await _mediator.Send(new FranchiseeRejectContractCommand(id, User.GetFranchiseeId(), request)));

        /// <summary>
        /// Franchisee upload file PDF đã ký.
        /// Chỉ cho phép khi hợp đồng đang ở trạng thái Sent.
        /// Sau khi upload → tự động trigger tạo tài khoản IAM và tạo Store.
        /// </summary>
        [HttpPost("{id}/signed-pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadSignedPdf(Guid id, IFormFile file)
            => Ok(await _mediator.Send(new UploadSignedContractCommand(file, id, User.GetFranchiseeId())));

        /// <summary>Task 3.9 — Franchisee xem hợp đồng (list)</summary>
        [HttpGet]
        public async Task<IActionResult> GetContracts(
            [FromQuery] string? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new ContractFilterDto { Status = status, Search = search, Page = page, PageSize = pageSize };
            return Ok(await _mediator.Send(new GetFranchiseeContractsQuery(User.GetFranchiseeId(), filter)));
        }

        /// <summary>Lấy danh sách hợp đồng đã ký đầy đủ (FullySigned)</summary>
        [HttpGet("signed")]
        public async Task<IActionResult> GetSignedContracts()
        {
            var filter = new ContractFilterDto { Status = "FullySigned", Page = 1, PageSize = 100 };
            return Ok(await _mediator.Send(new GetFranchiseeContractsQuery(User.GetFranchiseeId(), filter)));
        }

        /// <summary>Task 3.9 — Franchisee xem hợp đồng (detail)</summary> không cần thiết vì get all có cả list và detail rồi, nếu cần detail thì gọi get all rồi filter ra thôi, tránh tạo thêm endpoint
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetContractById(Guid id)
        //    => Ok(await _mediator.Send(new GetFranchiseeContractByIdQuery(id, User.GetFranchiseeId())));

        /// <summary>Lấy contractFileUrl theo ContractId (file PDF gốc hệ thống)</summary>
        [HttpGet("{id}/file-url")]
        public async Task<IActionResult> GetContractFileUrlById(Guid id)
            => Ok(await _mediator.Send(new GetFranchiseeContractFileUrlByIdQuery(id, User.GetFranchiseeId())));

        /// <summary>Lấy signed-file-url theo ContractId (file PDF franchisee đã ký nộp lại)</summary>
        [HttpGet("{id}/signed-file-url")]
        public async Task<IActionResult> GetSignedContractFileUrlById(Guid id)
            => Ok(await _mediator.Send(new GetFranchiseeSignedContractFileUrlByIdQuery(id, User.GetFranchiseeId())));
    }
}
