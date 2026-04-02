namespace IAM.Application.Features.Common.Dtos.AuthDtos
{
    public class ResetPasswordWithOtpRequestDto
    {
        public required string Email { get; set; }
        public required string OtpCode { get; set; }
        public required string NewPassword { get; set; }
    }
}
