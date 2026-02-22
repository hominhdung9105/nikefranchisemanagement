namespace IAM.Application.Dtos.PermissionDtos
{
    public class PermissionResponseDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
