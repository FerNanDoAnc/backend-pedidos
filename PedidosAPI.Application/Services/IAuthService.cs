using PedidosAPI.Application.DTOs;

namespace PedidosAPI.Application.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}