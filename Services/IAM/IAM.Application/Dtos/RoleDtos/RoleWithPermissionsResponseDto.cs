using IAM.Application.Dtos.PermissionDtos;

namespace IAM.Application.Dtos.RoleDtos
{
    public class RoleWithPermissionsResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<PermissionResponseDto> Permissions { get; set; } = new();
    }
}
