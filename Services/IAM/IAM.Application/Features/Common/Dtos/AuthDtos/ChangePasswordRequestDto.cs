namespace IAM.Application.Features.Common.Dtos.AuthDtos
{
    public class ChangePasswordRequestDto
    {
        public required string CurrentPassword { get; set; }
        public required string NewPassword { get; set; }
    }
}
