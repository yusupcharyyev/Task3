using Task3.Dtos.Auth;

namespace Task3.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto input);

        Task<AuthResultDto> LoginAsync(LoginDto input);

        // Issue a new JWT using a valid refresh token
        Task<AuthResultDto> RefreshAsync(string refreshToken);

        // Revoke a refresh token
        Task<bool> RevokeAsync(string refreshToken);
    }
}
