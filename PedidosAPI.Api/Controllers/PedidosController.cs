using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Application.Services;
using System.Security.Claims;

namespace PedidosAPI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly IValidator<CreatePedidoRequest> _createValidator;
    private readonly IValidator<UpdatePedidoRequest> _updateValidator;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(
        IPedidoService pedidoService,
        IValidator<CreatePedidoRequest> createValidator,
        IValidator<UpdatePedidoRequest> updateValidator,
        ILogger<PedidosController> logger)
    {
        _pedidoService = pedidoService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los pedidos activos
    /// </summary>
    /// <returns>Lista de pedidos</returns>
    /// <response code="200">Lista de pedidos obtenida exitosamente</response>
    /// <response code="401">No autorizado</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<PedidoResponse>>> GetAll()
    {
        try
        {
            var pedidos = await _pedidoService.GetAllAsync();
            _logger.LogInformation("Se obtuvieron todos los pedidos");
            return Ok(pedidos);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener pedidos: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Obtiene un pedido por su ID
    /// </summary>
    /// <param name="id">ID del pedido</param>
    /// <returns>Información del pedido</returns>
    /// <response code="200">Pedido encontrado</response>
    /// <response code="404">Pedido no encontrado</response>
    /// <response code="401">No autorizado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PedidoResponse>> GetById(int id)
    {
        try
        {
            var pedido = await _pedidoService.GetByIdAsync(id);

            if (pedido == null)
            {
                _logger.LogWarning($"Pedido con ID {id} no encontrado");
                return NotFound(new { message = $"Pedido con ID {id} no encontrado" });
            }

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener pedido {id}: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Crea un nuevo pedido
    /// </summary>
    /// <param name="request">Datos del pedido a crear</param>
    /// <returns>Pedido creado</returns>
    /// <response code="201">Pedido creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PedidoResponse>> Create([FromBody] CreatePedidoRequest request)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            var usuarioEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";
            var pedido = await _pedidoService.CreateAsync(request, usuarioEmail);

            _logger.LogInformation($"Pedido {pedido.NumeroPedido} creado por {usuarioEmail}");

            return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, pedido);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning($"Error al crear pedido: {ex.Message}");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al crear pedido: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Actualiza un pedido existente
    /// </summary>
    /// <param name="id">ID del pedido a actualizar</param>
    /// <param name="request">Datos a actualizar</param>
    /// <returns>Pedido actualizado</returns>
    /// <response code="200">Pedido actualizado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="404">Pedido no encontrado</response>
    /// <response code="401">No autorizado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PedidoResponse>> Update(int id, [FromBody] UpdatePedidoRequest request)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            var usuarioEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";
            var pedido = await _pedidoService.UpdateAsync(id, request, usuarioEmail);

            _logger.LogInformation($"Pedido {id} actualizado por {usuarioEmail}");

            return Ok(pedido);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning($"Pedido no encontrado: {ex.Message}");
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning($"Error al actualizar pedido: {ex.Message}");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al actualizar pedido: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Elimina un pedido (eliminación lógica)
    /// </summary>
    /// <param name="id">ID del pedido a eliminar</param>
    /// <returns>Resultado de la operación</returns>
    /// <response code="204">Pedido eliminado exitosamente</response>
    /// <response code="404">Pedido no encontrado</response>
    /// <response code="401">No autorizado</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var resultado = await _pedidoService.DeleteAsync(id);

            if (!resultado)
            {
                _logger.LogWarning($"Intento de eliminar pedido inexistente: {id}");
                return NotFound(new { message = $"Pedido con ID {id} no encontrado" });
            }

            var usuarioEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";
            _logger.LogInformation($"Pedido {id} eliminado por {usuarioEmail}");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al eliminar pedido {id}: {ex.Message}");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }
}