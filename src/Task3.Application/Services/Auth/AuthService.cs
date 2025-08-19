using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Task3.Dtos.Auth;
using Task3.Entities.Users;
using Task3.Entities.Auth;

namespace Task3.Services.Auth
{
    public class AuthService(IUserRepository users, IConfiguration configuration, IRefreshTokenRepository tokens) : IAuthService
    {
        private readonly IUserRepository _users = users;
        private readonly IConfiguration _configuration = configuration;
        private readonly IRefreshTokenRepository _tokens = tokens;

        public async Task<AuthResultDto> RegisterAsync(RegisterDto input)
        {
            var existing = await _users.GetByUserNameAsync(input.UserName);
            if (existing != null)
                return new AuthResultDto { Success = false, Error = "Kullanýcý adý daha önce alýnmýþ" };

            var user = new User
            {
                UserName = input.UserName,
                EmailAddress = input.EmailAddress,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(input.Password)
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            return await GenerateWithRefreshAsync(user);
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto input)
        {
            var user = await _users.GetByUserNameAsync(input.UserName);
            if (user == null || !BCrypt.Net.BCrypt.Verify(input.Password, user.PasswordHash))
                return new AuthResultDto { Success = false, Error = "Geçersiz kullanýcý adý veya þifre" };

            return await GenerateWithRefreshAsync(user);
        }

        public async Task<AuthResultDto> RefreshAsync(string refreshToken)
        {
            var token = await _tokens.GetAsync(refreshToken);
            if (token == null || token.IsExpired || token.IsRevoked)
                return new AuthResultDto { Success = false, Error = "Geçersiz refresh token" };

            var user = await _users.GetByIdAsync(token.UserId);
            if (user == null)
                return new AuthResultDto { Success = false, Error = "Kullanýcý bulunamadý" };

            // rotate refresh token
            token.RevokedAtUtc = DateTime.UtcNow;
            var newToken = CreateRefreshToken(user.Id);
            await _tokens.AddAsync(newToken);
            await _tokens.SaveChangesAsync();

            var jwt = GenerateJwt(user);
            return new AuthResultDto { Success = true, Token = jwt, RefreshToken = newToken.Token };
        }

        public async Task<bool> RevokeAsync(string refreshToken)
        {
            await _tokens.RevokeAsync(refreshToken);
            await _tokens.SaveChangesAsync();
            return true;
        }

        private async Task<AuthResultDto> GenerateWithRefreshAsync(User user)
        {
            var jwt = GenerateJwt(user);
            var rt = CreateRefreshToken(user.Id);
            await _tokens.AddAsync(rt);
            await _tokens.SaveChangesAsync();
            return new AuthResultDto { Success = true, Token = jwt, RefreshToken = rt.Token };
        }

        private string GenerateJwt(User user)
        {
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var key = _configuration["Jwt:Key"]!;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserName),
                new(JwtRegisteredClaimNames.Email, user.EmailAddress),
                new("uid", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static RefreshToken CreateRefreshToken(int userId)
        {
            return new RefreshToken
            {
                UserId = userId,
                Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
            };
        }
    }
}
