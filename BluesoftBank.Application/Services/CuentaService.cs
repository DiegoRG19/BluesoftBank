using BluesoftBankApi.Application.Interfaces;
using BluesoftBankApi.Domain.Entities;
using BluesoftBankApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BluesoftBankApi.Application.Services
{
    public class CuentaService : ICuentaService
    {
        private readonly AppDbContext _context;
        public CuentaService(AppDbContext context) => _context = context;

        public async Task ConsignarAsync(int cuentaId, decimal valor)
        {
            var cuenta = await _context.Cuentas.Include(c => c.Movimientos).FirstOrDefaultAsync(c => c.Id == cuentaId)
                ?? throw new KeyNotFoundException("Cuenta no encontrada");
            cuenta.Consignar(valor);
            await _context.SaveChangesAsync();
        }

        public async Task RetirarAsync(int cuentaId, decimal valor, string ciudad)
        {
            var cuenta = await _context.Cuentas.Include(c => c.Movimientos).FirstOrDefaultAsync(c => c.Id == cuentaId)
                ?? throw new KeyNotFoundException("Cuenta no encontrada");
            cuenta.Retirar(valor, ciudad);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> ConsultarSaldoAsync(int cuentaId)
        {
            var c = await _context.Cuentas.FindAsync(cuentaId) ?? throw new KeyNotFoundException("Cuenta no encontrada");
            return c.Saldo;
        }

        public async Task<IEnumerable<Movimiento>> ConsultarMovimientosAsync(int cuentaId, int take = 10)
        {
            return await _context.Movimientos
                .Where(m => m.CuentaId == cuentaId)
                .OrderByDescending(m => m.Fecha)
                .Take(take)
                .ToListAsync();
        }
    }
}
