using IAM.Application.Dtos.RoleDtos;
using IAM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace IAM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleRequestDto request)
        {
            var response = await _roleService.CreateRoleAsync(request);
            return CreatedAtAction(nameof(GetRoleWithPermissions), new { id = response.Id }, response);
        }

        [HttpGet("{id:guid}/permissions")]
        public async Task<IActionResult> GetRoleWithPermissions(Guid id)
        {
            var response = await _roleService.GetRoleWithPermissionsAsync(id);
            return Ok(response);
        }

        [HttpPost("{id:guid}/permissions")]
        public async Task<IActionResult> AddPermissionsToRole(Guid id, [FromBody] AssignPermissionsRequestDto request)
        {
            await _roleService.AssignPermissionsAsync(id, request);
            return Ok(new { message = "Permissions added successfully" });
        }

        [HttpDelete("{roleId:guid}/permissions/{permissionId:guid}")]
        public async Task<IActionResult> RemovePermissionFromRole(Guid roleId, Guid permissionId)
        {
            await _roleService.RemovePermissionFromRoleAsync(roleId, permissionId);
            return NoContent();
        }
    }
}
