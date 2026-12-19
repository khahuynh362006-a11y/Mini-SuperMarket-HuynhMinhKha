using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class AuthController : ControllerBase
    {
        private readonly TokenValidationParameters _jwtParameters;
        private readonly UserAccountStore _users;

        public AuthController(TokenValidationParameters jwtParameters, UserAccountStore users)
        {
            _jwtParameters = jwtParameters;
            _users = users;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            var account = _users.Authenticate(request.Username, request.Password);
            if (account is null)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            string token = GenerateJwtToken(account);
            return Ok(new { success = true, token, role = account.User.Role, account.User.Username, account.User.FullName });
        }

        private string GenerateJwtToken(UserAccountStore.AuthenticatedUser account)
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, account.User.Id.ToString()),
                    new Claim(ClaimTypes.Name, account.User.Username),
                    new Claim(ClaimTypes.Role, account.User.Role),
                    new Claim(UserAccountStore.AccountVersionClaim, account.Version)
                }),
                Issuer = _jwtParameters.ValidIssuer,
                Audience = _jwtParameters.ValidAudience,
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(_jwtParameters.IssuerSigningKey,
                    SecurityAlgorithms.HmacSha256)
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }
    }

    public sealed class LoginRequestDto
    {
        [Required]
        [StringLength(32)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
