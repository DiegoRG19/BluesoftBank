using BluesoftBankApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using BluesoftBankApi.API.DTOs.Requests;
using BluesoftBankApi.API.DTOs.Responses;
using FluentValidation;

namespace BluesoftBankApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly ICuentaService _service;
        private readonly IValidator<ConsignarRequest> _consignarValidator;
        private readonly IValidator<RetirarRequest> _retirarValidator;

        public CuentasController(
            ICuentaService service,
            IValidator<ConsignarRequest> consignarValidator,
            IValidator<RetirarRequest> retirarValidator)
        {
            _service = service;
            _consignarValidator = consignarValidator;
            _retirarValidator = retirarValidator;
        }

        [HttpGet("saldo/{id}")]
        public async Task<ActionResult<ApiResponse<decimal>>> Saldo(int id)
        {
            try 
            { 
                var saldo = await _service.ConsultarSaldoAsync(id);
                return Ok(ApiResponse<decimal>.SuccessResult(saldo, "Saldo consultado exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<decimal>.ErrorResult("Error al consultar el saldo", new List<string> { ex.Message }));
            }
        }

        [HttpGet("movimientos/{id}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MovimientoResponse>>>> Movimientos(int id)
        {
            try 
            { 
                var movimientos = await _service.ConsultarMovimientosAsync(id);
                var movimientosResponse = movimientos.Select(m => new MovimientoResponse
                {
                    Id = m.Id,
                    Tipo = m.Tipo,
                    Valor = m.Valor,
                    Fecha = m.Fecha,
                    Ciudad = m.Ciudad,
                    CuentaId = m.CuentaId
                });
                
                return Ok(ApiResponse<IEnumerable<MovimientoResponse>>.SuccessResult(movimientosResponse, "Movimientos consultados exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<MovimientoResponse>>.ErrorResult("Error al consultar los movimientos", new List<string> { ex.Message }));
            }
        }

        [HttpPost("consignar")]
        public async Task<ActionResult<ApiResponse>> Consignar([FromBody] ConsignarRequest request)
        {
            var validationResult = await _consignarValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.ErrorResult("Datos de entrada inválidos", errors));
            }

            try
            {
                await _service.ConsignarAsync(request.CuentaId, request.Valor);
                return Ok(ApiResponse.SuccessResult("Consignación realizada exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.ErrorResult("Error al realizar la consignación", new List<string> { ex.Message }));
            }
        }

        [HttpPost("retirar")]
        public async Task<ActionResult<ApiResponse>> Retirar([FromBody] RetirarRequest request)
        {
            var validationResult = await _retirarValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.ErrorResult("Datos de entrada inválidos", errors));
            }

            try
            {
                await _service.RetirarAsync(request.CuentaId, request.Valor, request.Ciudad);
                return Ok(ApiResponse.SuccessResult("Retiro realizado exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.ErrorResult("Error al realizar el retiro", new List<string> { ex.Message }));
            }
        }
    }
}
