using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Dtos.UserDtos;
using IAM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IAM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("{id:guid}/activate")]
        public async Task<IActionResult> Activate(Guid id)
        {
            await _userService.ActivateUserAsync(id);
            return Ok();
        }

        [HttpPost("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            await _userService.DeactivateUserAsync(id);
            return Ok();
        }

        [HttpPost("{id:guid}/lock")]
        public async Task<IActionResult> Lock(Guid id)
        {
            await _userService.LockUserAsync(id);
            return Ok();
        }

        [HttpPost("{id:guid}/roles")]
        public async Task<IActionResult> AssignRoles(Guid id, [FromBody] AssignRolesRequestDto request)
        {
            await _userService.AssignRolesAsync(id, request);
            return Ok();
        }

        [HttpPost("staff/by-stores")]
        public async Task<IActionResult> GetStaffByStores([FromBody] StaffUserRequestDto request)
        {
            if (request.StoreIds == null || !request.StoreIds.Any())
            {
                return BadRequest(new { message = "StoreIds cannot be empty" });
            }

            var staff = await _userService.GetStaffByStoresAsync(request.StoreIds, request.Role);
            return Ok(staff);
        }

        /// <summary>
        /// Consultant (or Admin/Franchisee) get all staff and managers of a specific store.
        /// </summary>
        [HttpGet("store/{storeId:guid}/staff")]
        [Authorize(Roles = "Admin,Franchisee")]
        public async Task<IActionResult> GetStaffByStore(Guid storeId, [FromQuery] string? role = null)
        {
            var staff = await _userService.GetStaffByStoresAsync(new List<Guid> { storeId }, role);
            return Ok(staff);
        }

        /// <summary>
        /// Franchisee tạo tài khoản nhân viên (Staff / Manager) cho store của mình.
        /// FranchiseeId được lấy tự động từ JWT token.
        /// </summary>
        [HttpPost("staff")]
        [Authorize(Roles = "Franchisee")]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var franchiseeId = GetCurrentFranchiseeId();
            if (franchiseeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify franchisee from token." });

            var storeIdClaim = User.FindFirst("storeId")?.Value;
            if (string.IsNullOrEmpty(storeIdClaim) || !Guid.TryParse(storeIdClaim, out var storeId))
                return Unauthorized(new { message = "Cannot identify store from token." });

            // Gán FranchiseeId và StoreId từ JWT, bỏ qua giá trị client gửi lên
            request.FranchiseeId = franchiseeId;
            request.StoreId = storeId;

            try
            {
                var result = await _userService.CreateStaffAsync(request);
                return Created($"/api/user/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lấy danh sách nhân viên thuộc một Franchisee cụ thể.
        /// Filter dựa trên StaffProfile.AssignedBy (= franchiseeId người tạo).
        /// </summary>
        [HttpGet("franchisee/{franchiseeId:guid}/staff")]
        [Authorize(Roles = "Franchisee,Admin")]
        public async Task<IActionResult> GetStaffByFranchisee(Guid franchiseeId, [FromQuery] string? role = null)
        {
            var staff = await _userService.GetStaffByFranchiseeAsync(franchiseeId, role);
            return Ok(staff);
        }

        // ─── JWT Claim Helpers ───────────────────────────────────────────────

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }

        private Guid GetCurrentFranchiseeId()
        {
            var value = User.FindFirst("franchiseeId")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}
