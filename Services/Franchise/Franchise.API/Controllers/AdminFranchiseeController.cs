using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchisees")]
    [ApiController]
    [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminFranchiseeController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;

        public AdminFranchiseeController(IAdminFranchiseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Admin lấy toàn bộ Franchisee (có phân trang)
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllFranchisees(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllFranchiseesAsync(page, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Task 2.6 — Xem danh sách Franchisee
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetFranchisees(
            [FromQuery] FranchiseeStatus? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new FranchiseeFilterDto
            {
                Status = status,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetFranchiseesAsync(filter);
            return Ok(result);
        }
    }
}
