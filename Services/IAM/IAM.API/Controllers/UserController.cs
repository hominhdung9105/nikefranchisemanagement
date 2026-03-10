using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Dtos.UserDtos;
using IAM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
    }
}
