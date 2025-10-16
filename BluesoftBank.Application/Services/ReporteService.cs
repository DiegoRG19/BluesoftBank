using BluesoftBankApi.Application.Interfaces;
using BluesoftBankApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BluesoftBankApi.Application.Services
{
    public class ReporteService : IReporteService
    {
        private readonly AppDbContext _context;
        public ReporteService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<object>> ClientesMasActivosAsync(int mes, int anio)
        {
            var resultado = await _context.Clientes
                .Select(c => new {
                    Cliente = c.Nombre,
                    Transacciones = c.Cuentas.SelectMany(x => x.Movimientos)
                        .Count(m => m.Fecha.Month == mes && m.Fecha.Year == anio)
                })
                .OrderByDescending(x => x.Transacciones)
                .ToListAsync();
            return resultado;
        }

        public async Task<IEnumerable<object>> RetirosFueraCiudadAsync(decimal montoMinimo)
        {
            var resultado = await _context.Clientes
                .Select(c => new {
                    Cliente = c.Nombre,
                    TotalRetiros = c.Cuentas
                        .SelectMany(cuenta => cuenta.Movimientos
                            .Where(m => m.Tipo == "Retiro" && m.Ciudad != cuenta.CiudadOrigen)
                            .Select(m => m.Valor))
                        .Sum()
                })
                .Where(x => x.TotalRetiros > montoMinimo)
                .ToListAsync();
            return resultado;
        }
    }
}
