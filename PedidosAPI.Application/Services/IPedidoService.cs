using PedidosAPI.Application.DTOs;

namespace PedidosAPI.Application.Services;

public interface IPedidoService
{
    Task<IEnumerable<PedidoResponse>> GetAllAsync();
    Task<PedidoResponse?> GetByIdAsync(int id);
    Task<PedidoResponse> CreateAsync(CreatePedidoRequest request, string usuarioEmail);
    Task<PedidoResponse> UpdateAsync(int id, UpdatePedidoRequest request, string usuarioEmail);
    Task<bool> DeleteAsync(int id);
}