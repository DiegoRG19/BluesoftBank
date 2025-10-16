using BluesoftBankApi.API.DTOs.Requests;
using FluentValidation;

namespace BluesoftBankApi.API.Validators
{
    public class ReporteClientesActivosRequestValidator : AbstractValidator<ReporteClientesActivosRequest>
    {
        public ReporteClientesActivosRequestValidator()
        {
            RuleFor(x => x.Mes)
                .InclusiveBetween(1, 12)
                .WithMessage("El mes debe estar entre 1 y 12");

            RuleFor(x => x.Anio)
                .InclusiveBetween(2020, 2030)
                .WithMessage("El año debe estar entre 2020 y 2030");
        }
    }

    public class ReporteRetirosFueraCiudadRequestValidator : AbstractValidator<ReporteRetirosFueraCiudadRequest>
    {
        public ReporteRetirosFueraCiudadRequestValidator()
        {
            RuleFor(x => x.MontoMinimo)
                .GreaterThan(0)
                .WithMessage("El monto mínimo debe ser mayor a 0")
                .LessThanOrEqualTo(100000000)
                .WithMessage("El monto mínimo no puede exceder $100,000,000");
        }
    }
}
