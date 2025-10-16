using BluesoftBankApi.API.DTOs.Requests;
using FluentValidation;

namespace BluesoftBankApi.API.Validators
{
    public class ConsignarRequestValidator : AbstractValidator<ConsignarRequest>
    {
        public ConsignarRequestValidator()
        {
            RuleFor(x => x.CuentaId)
                .GreaterThan(0)
                .WithMessage("El ID de la cuenta debe ser un número positivo");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage("El valor debe ser mayor a 0")
                .LessThanOrEqualTo(10000000)
                .WithMessage("El valor no puede exceder $10,000,000 por transacción");
        }
    }
}
