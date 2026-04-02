namespace Franchise.Application.Features.Common.Dtos;

public class GuestContractAccessResponseDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ContractFileUrl { get; set; }
    public DateTime? SigningTokenExpiresAt { get; set; }
    public string RecipientEmailMasked { get; set; } = string.Empty;
    public bool RequiresOtpVerification { get; set; }
}

public class GuestContractSigningOtpVerifyRequestDto
{
    public required string OtpCode { get; set; }
}

public class GuestContractSigningVerificationResponseDto
{
    public required string VerificationToken { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
