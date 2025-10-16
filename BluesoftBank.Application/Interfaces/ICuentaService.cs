using BluesoftBankApi.Domain.Entities;

namespace BluesoftBankApi.Application.Interfaces
{
    public interface ICuentaService
    {
        Task<decimal> ConsultarSaldoAsync(int cuentaId);
        Task<IEnumerable<Movimiento>> ConsultarMovimientosAsync(int cuentaId, int take = 10);
        Task ConsignarAsync(int cuentaId, decimal valor);
        Task RetirarAsync(int cuentaId, decimal valor, string ciudad);
    }
}
