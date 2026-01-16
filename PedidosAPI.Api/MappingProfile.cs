using AutoMapper;
using PedidosAPI.Application.DTOs;
using PedidosAPI.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PedidosAPI.Api;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Pedido, PedidoResponse>();
    }
}