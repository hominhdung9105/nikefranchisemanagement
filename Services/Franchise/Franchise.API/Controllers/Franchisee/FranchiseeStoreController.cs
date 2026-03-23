//using Shared.Common.Extensions;
//using Franchise.Application.Features.Common.Dtos;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authorization;
//using MediatR;
//using Franchise.Application.Features.Franchisee.Queries.GetFranchiseeStores;

//namespace Franchise.API.Controllers
//{
//    [Route("api/franchisee/stores")]
//    [ApiController]
//    [Authorize(Roles = "Franchisee")]
//    public class FranchiseeStoreController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public FranchiseeStoreController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        /// <summary>
//        /// Task 3.4 — Franchisee xem danh sách Store của mình
//        /// </summary>
//        [HttpGet]
//        public async Task<IActionResult> GetStores(
//            [FromQuery] string? search,
//            [FromQuery] string? status,
//            [FromQuery] int page = 1,
//            [FromQuery] int pageSize = 20)
//        {
//            var franchiseeId = User.GetFranchiseeId();

//            var filter = new StoreFilterDto
//            {
//                Search = search,
//                Status = status,
//                Page = page,
//                PageSize = pageSize
//            };

//            var result = await _mediator.Send(new GetFranchiseeStoresQuery(franchiseeId, filter));
//            if (!result.Succeeded)
//            {
//                return BadRequest(result);
//            }

//            return Ok(result);
//        }
//    }
//}
