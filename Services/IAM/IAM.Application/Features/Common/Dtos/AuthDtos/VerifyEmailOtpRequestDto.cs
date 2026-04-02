namespace IAM.Application.Features.Common.Dtos.AuthDtos
{
    public class VerifyEmailOtpRequestDto
    {
        public required string Email { get; set; }
        public required string OtpCode { get; set; }
    }
}

