using BCrypt.Net;
using ControlIngresosEgresos.Api.Data;
using ControlIngresosEgresos.Api.Interfaces;
using ControlIngresosEgresos.Api.Models;
using ControlIngresosEgresos.Api.DTOs;
using Microsoft.EntityFrameworkCore;

// 🔐 JWT
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ControlIngresosEgresos.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<Usuario> RegisterAsync(string nombre, string email, string password)
        {
            var existe = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Email == email);

            if (existe != null)
                throw new Exception("El usuario ya existe");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var persona = new Persona
            {
                Nombre = nombre,
                Email = email,
                Estado = "Activo",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = 1
            };

            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();

            var usuario = new Usuario
            {
                Nombre = nombre,
                Email = email,
                PasswordHash = passwordHash,
                Rol = "Miembro",
                Estado = "Activo",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = 1,
                IdPersona = persona.IdPersona
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }

        // 🔐 LOGIN CON TOKEN (USANDO DTO)
        public async Task<LoginResponseDto?> LoginAsync(string email, string password)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Email == email);

            if (usuario == null)
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash);

            if (!valid)
                return null;

            // 🔐 GENERAR TOKEN
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"])
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(jwtSettings["ExpireMinutes"])
                ),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // 🔥 DEVOLVER DTO
            return new LoginResponseDto
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol,
                Token = tokenString
            };
        }
    }
}