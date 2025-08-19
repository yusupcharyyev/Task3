using Task3.Entities.Users;

namespace Task3.Entities.Auth
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken> GetAsync(string token);
        Task<List<RefreshToken>> GetUserTokensAsync(int userId);
        Task RevokeAsync(string token);
        Task SaveChangesAsync();
    }
}
