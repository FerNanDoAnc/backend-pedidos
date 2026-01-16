using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Domain.Entities;
using PedidosAPI.Infrastructure.Data;

namespace PedidosAPI.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly PedidosDbContext _context;
    private readonly IMapper _mapper;

    public PedidoService(PedidosDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PedidoResponse>> GetAllAsync()
    {
        var pedidos = await _context.Pedidos
            .Where(p => p.EsActivo)
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync();

        return _mapper.Map<IEnumerable<PedidoResponse>>(pedidos);
    }

    public async Task<PedidoResponse?> GetByIdAsync(int id)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.Id == id && p.EsActivo);

        if (pedido == null)
            return null;

        return _mapper.Map<PedidoResponse>(pedido);
    }

    public async Task<PedidoResponse> CreateAsync(CreatePedidoRequest request, string usuarioEmail)
    {
        // Validar que el número de pedido sea único
        var numeroPedidoExiste = await _context.Pedidos
            .AnyAsync(p => p.NumeroPedido == request.NumeroPedido && p.EsActivo);

        if (numeroPedidoExiste)
            throw new InvalidOperationException($"El número de pedido {request.NumeroPedido} ya existe");

        // Validar que el total sea mayor a 0
        if (request.Total <= 0)
            throw new InvalidOperationException("El total debe ser mayor a 0");

        var pedido = new Pedido
        {
            NumeroPedido = request.NumeroPedido,
            Cliente = request.Cliente,
            Fecha = DateTime.UtcNow,
            Total = request.Total,
            Estado = request.Estado,
            EsActivo = true,
            CreadoPor = usuarioEmail,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        return _mapper.Map<PedidoResponse>(pedido);
    }

    public async Task<PedidoResponse> UpdateAsync(int id, UpdatePedidoRequest request, string usuarioEmail)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.Id == id && p.EsActivo);

        if (pedido == null)
            throw new KeyNotFoundException($"Pedido con ID {id} no encontrado");

        // Validar que el total sea mayor a 0
        if (request.Total <= 0)
            throw new InvalidOperationException("El total debe ser mayor a 0");

        pedido.Cliente = request.Cliente;
        pedido.Total = request.Total;
        pedido.Estado = request.Estado;
        pedido.ModificadoPor = usuarioEmail;
        pedido.FechaModificacion = DateTime.UtcNow;

        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();

        return _mapper.Map<PedidoResponse>(pedido);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.Id == id && p.EsActivo);

        if (pedido == null)
            return false;

        // Eliminación lógica
        pedido.EsActivo = false;
        pedido.ModificadoPor = "SYSTEM";
        pedido.FechaModificacion = DateTime.UtcNow;

        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();

        return true;
    }
}