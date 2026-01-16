using Microsoft.AspNetCore.Mvc;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Services;

namespace PedidosAPI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Autentica un usuario y retorna un JWT Token
    /// </summary>
    /// <param name="request">Credenciales del usuario</param>
    /// <returns>JWT Token con información de expiración</returns>
    /// <response code="200">Login exitoso</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">Credenciales inválidas</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest("Email y contraseña son requeridos");

            var response = await _authService.LoginAsync(request);
            _logger.LogInformation($"Usuario {request.Email} autenticado exitosamente");

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Intento de login fallido para {request.Email}: {ex.Message}");
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error en login: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }
}