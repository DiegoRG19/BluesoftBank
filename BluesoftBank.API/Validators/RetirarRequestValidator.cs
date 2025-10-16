using BluesoftBankApi.API.DTOs.Requests;
using FluentValidation;

namespace BluesoftBankApi.API.Validators
{
    public class RetirarRequestValidator : AbstractValidator<RetirarRequest>
    {
        public RetirarRequestValidator()
        {
            RuleFor(x => x.CuentaId)
                .GreaterThan(0)
                .WithMessage("El ID de la cuenta debe ser un número positivo");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage("El valor debe ser mayor a 0")
                .LessThanOrEqualTo(5000000)
                .WithMessage("El valor no puede exceder $5,000,000 por retiro");

            RuleFor(x => x.Ciudad)
                .NotEmpty()
                .WithMessage("La ciudad es obligatoria")
                .Length(2, 100)
                .WithMessage("La ciudad debe tener entre 2 y 100 caracteres")
                .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$")
                .WithMessage("La ciudad solo puede contener letras y espacios");
        }
    }
}
