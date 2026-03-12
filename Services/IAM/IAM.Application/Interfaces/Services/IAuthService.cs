using IAM.Application.Dtos.AuthDtos;

namespace IAM.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDto> LoginAsync(LoginRequestDto request);
        Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<TokenResponseDto> RegisterAsync(RegisterRequestDto request);
        Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request);
        Task LogoutAsync(string refreshToken);
    }
}
