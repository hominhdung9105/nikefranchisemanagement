namespace IAM.Application.Dtos.AuthDtos
{
    public class VerifyEmailOtpRequestDto
    {
        public required string Email { get; set; }
        public required string OtpCode { get; set; }
    }
}

