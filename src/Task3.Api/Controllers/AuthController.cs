using Microsoft.AspNetCore.Mvc;
using Task3.Dtos.Auth;
using Task3.Services.Auth;

namespace Task3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        private readonly IAuthService _auth = auth;

        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] RegisterDto input)
        {
            var result = await _auth.RegisterAsync(input);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginDto input)
        {
            var result = await _auth.LoginAsync(input);
            if (!result.Success) return Unauthorized(result);
            return Ok(result);
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResultDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            var result = await _auth.RefreshAsync(refreshToken);
            if (!result.Success) return Unauthorized(result);
            return Ok(result);
        }

        [HttpPost("revoke")]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Revoke([FromBody] string refreshToken)
        {
            var ok = await _auth.RevokeAsync(refreshToken);
            if (!ok) return BadRequest();
            return NoContent();
        }
    }
}
