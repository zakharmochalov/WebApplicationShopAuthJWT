
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using WebApplicationShop.Models;

namespace WebApplicationShop.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        private readonly SymmetricSecurityKey _signingKey;

        public JwtService(
            IConfiguration configuration,
            SymmetricSecurityKey signingKey)
        {
            _configuration = configuration;
            _signingKey = signingKey;
        }

        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.Email),
                new Claim("role", user.Role?.Name
                    ?? throw new InvalidOperationException("Role is missing")),
                new Claim("jti", Guid.NewGuid().ToString())
            };

            var credentials = new SigningCredentials(
                _signingKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(
                    _configuration.GetValue<int>("Jwt:ExpireMinutes")),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
