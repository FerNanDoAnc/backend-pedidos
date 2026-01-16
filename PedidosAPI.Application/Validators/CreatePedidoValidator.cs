using FluentValidation;
using PedidosAPI.Application.DTOs;

namespace PedidosAPI.Application.Validators;

public class CreatePedidoValidator : AbstractValidator<CreatePedidoRequest>
{
    public CreatePedidoValidator()
    {
        RuleFor(x => x.NumeroPedido)
            .NotEmpty().WithMessage("El número de pedido es requerido")
            .Length(3, 50).WithMessage("El número de pedido debe tener entre 3 y 50 caracteres");

        RuleFor(x => x.Cliente)
            .NotEmpty().WithMessage("El cliente es requerido")
            .Length(3, 150).WithMessage("El cliente debe tener entre 3 y 150 caracteres");

        RuleFor(x => x.Total)
            .GreaterThan(0).WithMessage("El total debe ser mayor a 0");

        RuleFor(x => x.Estado)
            .NotEmpty().WithMessage("El estado es requerido")
            .Must(x => new[] { "Registrado", "Procesando", "Completado", "Cancelado" }.Contains(x))
            .WithMessage("Estado inválido");
    }
}

public class UpdatePedidoValidator : AbstractValidator<UpdatePedidoRequest>
{
    public UpdatePedidoValidator()
    {
        RuleFor(x => x.Cliente)
            .NotEmpty().WithMessage("El cliente es requerido")
            .Length(3, 150).WithMessage("El cliente debe tener entre 3 y 150 caracteres");

        RuleFor(x => x.Total)
            .GreaterThan(0).WithMessage("El total debe ser mayor a 0");

        RuleFor(x => x.Estado)
            .NotEmpty().WithMessage("El estado es requerido")
            .Must(x => new[] { "Registrado", "Procesando", "Completado", "Cancelado" }.Contains(x))
            .WithMessage("Estado inválido");
    }
}