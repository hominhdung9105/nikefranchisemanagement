namespace IAM.Application.Features.Common.Dtos.AuthDtos
{
    public class TokenResponseDto
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required UserInfoDto User { get; set; }
    }

    public class UserInfoDto
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Role { get; set; }
        public string? FullName { get; set; }
        public string? PreferredRegion { get; set; }
        public string? StoreId { get; set; }
        public string? FranchiseeId { get; set; }
    }
}

