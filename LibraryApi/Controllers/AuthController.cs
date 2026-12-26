using Microsoft.AspNetCore.Mvc;
using LibraryApi.DTOs;
using LibraryApi.Services;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (System.Text.Encoding.UTF8.GetByteCount(dto.Password) > 72)
                return BadRequest(new { message = "Password must be at most 72 UTF-8 bytes." });
            var result = await _auth.RegisterAsync(dto);
            if (result == null) return BadRequest("Email already exists.");
            return Ok(new { message = result });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _auth.LoginAsync(dto);
            if (token == null) return Unauthorized("Invalid email or password.");
            return Ok(new { token = token.Token, role = token.Role });
        }
    }
}