namespace Franchise.Application.Features.Common.Dtos;

public class GuestContractSigningOtpVerifyRequestDto
{
    public required string OtpCode { get; set; }
}

public class GuestContractSigningVerificationResponseDto
{
    public required string VerificationToken { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
