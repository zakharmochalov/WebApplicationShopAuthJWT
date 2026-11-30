
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationShop.Data;
using WebApplicationShop.Models;
using WebApplicationShop.Services;

namespace WebApplicationShop.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        private readonly PasswordHasher<User> _hasher = new();

        public AuthApiController(
            AppDbContext context,
            JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(
                    u => u.Email == request.Email);

            if (user == null ||
                _hasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    request.Password)
                == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Неверный email или пароль"
                });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                access_token = token,
                token_type = "Bearer",
                email = user.Email,
                role = user.Role!.Name
            });
        }
    }
}
