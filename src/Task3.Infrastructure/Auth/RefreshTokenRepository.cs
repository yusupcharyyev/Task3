using Microsoft.EntityFrameworkCore;
using Task3.Data;
using Task3.Entities.Auth;
using Task3.Entities.Users;

namespace Task3.Auth
{
    public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
    {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(RefreshToken token)
        {
            await _context.Set<RefreshToken>().AddAsync(token);
        }

        public async Task<RefreshToken> GetAsync(string token)
        {
            return await _context.Set<RefreshToken>().FirstOrDefaultAsync(t => t.Token == token);
        }

        public async Task<List<RefreshToken>> GetUserTokensAsync(int userId)
        {
            return await _context.Set<RefreshToken>().Where(t => t.UserId == userId && !t.IsRevoked).ToListAsync();
        }

        public async Task RevokeAsync(string token)
        {
            var rt = await GetAsync(token);
            if (rt != null)
            {
                rt.RevokedAtUtc = DateTime.UtcNow;
                _context.Set<RefreshToken>().Update(rt);
            }
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
