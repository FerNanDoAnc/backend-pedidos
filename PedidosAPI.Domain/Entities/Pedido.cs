namespace PedidosAPI.Domain.Entities;

/// <summary>
/// Entidad de dominio para Pedidos
/// </summary>
public class Pedido
{
    public int Id { get; set; }

    /// <summary>
    /// Número único del pedido (ej: PED-001)
    /// </summary>
    public string NumeroPedido { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del cliente
    /// </summary>
    public string Cliente { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de registro del pedido
    /// </summary>
    public DateTime Fecha { get; set; }

    /// <summary>
    /// Total del pedido
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// Estado del pedido (Registrado, Procesando, Completado, Cancelado)
    /// </summary>
    public string Estado { get; set; } = "Registrado";

    /// <summary>
    /// Indicador de eliminación lógica
    /// </summary>
    public bool EsActivo { get; set; } = true;

    /// <summary>
    /// Auditoría: usuario que creó
    /// </summary>
    public string? CreadoPor { get; set; }

    /// <summary>
    /// Auditoría: fecha de creación
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Auditoría: usuario que modificó
    /// </summary>
    public string? ModificadoPor { get; set; }

    /// <summary>
    /// Auditoría: fecha de modificación
    /// </summary>
    public DateTime? FechaModificacion { get; set; }
}