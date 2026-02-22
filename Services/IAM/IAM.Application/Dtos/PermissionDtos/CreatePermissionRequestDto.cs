using System.ComponentModel.DataAnnotations;

namespace IAM.Application.Dtos.PermissionDtos
{
    public class CreatePermissionRequestDto
    {
        [Required]
        public string Code { get; set; } = null!;

        public string? Description { get; set; }
    }
}
