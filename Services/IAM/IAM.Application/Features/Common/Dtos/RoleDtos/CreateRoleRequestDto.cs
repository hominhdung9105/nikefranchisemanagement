using System;

namespace IAM.Application.Features.Common.Dtos.RoleDtos
{
    public class CreateRoleRequestDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
