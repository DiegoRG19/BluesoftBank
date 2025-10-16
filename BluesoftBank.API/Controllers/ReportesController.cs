using BluesoftBankApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using BluesoftBankApi.API.DTOs.Requests;
using BluesoftBankApi.API.DTOs.Responses;
using FluentValidation;

namespace BluesoftBankApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _service;
        private readonly IValidator<ReporteClientesActivosRequest> _clientesActivosValidator;
        private readonly IValidator<ReporteRetirosFueraCiudadRequest> _retirosFueraCiudadValidator;

        public ReportesController(
            IReporteService service,
            IValidator<ReporteClientesActivosRequest> clientesActivosValidator,
            IValidator<ReporteRetirosFueraCiudadRequest> retirosFueraCiudadValidator)
        {
            _service = service;
            _clientesActivosValidator = clientesActivosValidator;
            _retirosFueraCiudadValidator = retirosFueraCiudadValidator;
        }

        [HttpGet("clientes-mas-activos")]
        public async Task<ActionResult<ApiResponse<IEnumerable<ClienteActivoResponse>>>> ClientesMasActivos([FromQuery] ReporteClientesActivosRequest request)
        {
            var dt = DateTime.UtcNow;
            if (request.Mes == 0) request.Mes = dt.Month;
            if (request.Anio == 0) request.Anio = dt.Year;

            var validationResult = await _clientesActivosValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<IEnumerable<ClienteActivoResponse>>.ErrorResult("Parámetros de entrada inválidos", errors));
            }

            try
            {
                var resultado = await _service.ClientesMasActivosAsync(request.Mes, request.Anio);
                var clientesActivos = resultado.Select(c => new ClienteActivoResponse
                {
                    Cliente = c.GetType().GetProperty("Cliente")?.GetValue(c)?.ToString() ?? "",
                    Transacciones = (int)(c.GetType().GetProperty("Transacciones")?.GetValue(c) ?? 0)
                });

                return Ok(ApiResponse<IEnumerable<ClienteActivoResponse>>.SuccessResult(clientesActivos, "Reporte generado exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<ClienteActivoResponse>>.ErrorResult("Error al generar el reporte", new List<string> { ex.Message }));
            }
        }

        [HttpGet("retiros-fuera-ciudad")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RetiroFueraCiudadResponse>>>> RetirosFueraCiudad([FromQuery] ReporteRetirosFueraCiudadRequest request)
        {
            var validationResult = await _retirosFueraCiudadValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<IEnumerable<RetiroFueraCiudadResponse>>.ErrorResult("Parámetros de entrada inválidos", errors));
            }

            try
            {
                var resultado = await _service.RetirosFueraCiudadAsync(request.MontoMinimo);
                var retirosFueraCiudad = resultado.Select(r => new RetiroFueraCiudadResponse
                {
                    Cliente = r.GetType().GetProperty("Cliente")?.GetValue(r)?.ToString() ?? "",
                    TotalRetiros = (decimal)(r.GetType().GetProperty("TotalRetiros")?.GetValue(r) ?? 0)
                });

                return Ok(ApiResponse<IEnumerable<RetiroFueraCiudadResponse>>.SuccessResult(retirosFueraCiudad, "Reporte generado exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<RetiroFueraCiudadResponse>>.ErrorResult("Error al generar el reporte", new List<string> { ex.Message }));
            }
        }
    }
}
