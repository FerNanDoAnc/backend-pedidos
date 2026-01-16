using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace PedidosAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly PedidosDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(PedidosDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Buscar usuario
        var usuario = _context.Usuarios
            .FirstOrDefault(u => u.Email == request.Email && u.EsActivo);

        if (usuario == null)
            throw new UnauthorizedAccessException("Credenciales inválidas");

        // Validar contraseña
        var passwordValido = BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash);
        if (!passwordValido)
            throw new UnauthorizedAccessException("Credenciales inválidas");

        // Generar JWT
        var token = GenerateJwtToken(usuario);

        return new LoginResponse
        {
            Token = token,
            ExpiresIn = 3600,
            Rol = usuario.Rol
        };
    }

    private string GenerateJwtToken(Domain.Entities.Usuario usuario)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32)
            throw new InvalidOperationException("JWT Key no configurada correctamente");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim("UserId", usuario.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}