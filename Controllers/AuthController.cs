using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TesteApp.DTOs;
using TesteApp.Data;
using TesteApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace TesteApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IConfiguration config, AppDbContext db) : ControllerBase
    {
        private readonly IConfiguration _config = config;
        private readonly AppDbContext _db = db;

        // ✅ Registro de novo usuário
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserLoginDto userDto)
        {
            if (string.IsNullOrWhiteSpace(userDto.Username) || string.IsNullOrWhiteSpace(userDto.Password))
                return BadRequest("Usuário e senha são obrigatórios.");

            // Verifica se usuário já existe
            if (await _db.Users.AnyAsync(u => u.Username == userDto.Username))
                return Conflict("Usuário já existe.");

            // 🔒 Cria o hash da senha (simples, use BCrypt em produção)
            var passwordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(userDto.Password));

            var user = new User
            {
                Username = userDto.Username,
                PasswordHash = passwordHash
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Usuário registrado com sucesso." });
        }

        // ✅ Login com usuário do banco
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto login)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == login.Username);
            if (user == null)
                return Unauthorized("Usuário não encontrado.");

            var passwordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(login.Password));
            if (user.PasswordHash != passwordHash)
                return Unauthorized("Senha incorreta.");

            // Gera token JWT
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"] ?? "Y2hhdmUtZGUtc2VndXJhLXN1cGVyLXRvcHMtc2VjcmV0");
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim("userId", user.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            return Ok(new { token = jwt });
        }
    }
}
