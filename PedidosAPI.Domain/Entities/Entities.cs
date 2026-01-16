namespace PedidosAPI.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = "User"; // User, Admin
    public bool EsActivo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
}