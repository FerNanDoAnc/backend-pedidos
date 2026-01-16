namespace PedidosAPI.Application.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string Rol { get; set; } = string.Empty;
}