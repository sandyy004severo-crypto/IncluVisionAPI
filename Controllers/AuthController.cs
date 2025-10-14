using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IncluVisionAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly string _jwtKey;

        public AuthController(IConfiguration config)
        {
            // Lê a chave do appsettings.json → "Jwt:Key"
            _jwtKey = config["Jwt:Key"]
                      ?? throw new InvalidOperationException("Jwt:Key não configurada.");
            // Opcional: valida tamanho mínimo (HS256 exige >= 32 bytes)
            if (Encoding.UTF8.GetByteCount(_jwtKey) < 32)
                throw new InvalidOperationException("Jwt:Key precisa ter pelo menos 32 bytes (HS256).");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Username != "admin" || request.Password != "123")
                return Unauthorized();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey)); // >= 32 bytes
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: new[] { new Claim(ClaimTypes.Name, request.Username) },
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = tokenString });
        }

        public class LoginRequest
        {
            public string Username { get; set; } = default!;
            public string Password { get; set; } = default!;
        }
    }
}
