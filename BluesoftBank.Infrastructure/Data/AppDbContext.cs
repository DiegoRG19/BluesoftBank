using BluesoftBankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BluesoftBankApi.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Cuenta> Cuentas => Set<Cuenta>();
        public DbSet<Movimiento> Movimientos => Set<Movimiento>();
    }

    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            //context.Database.EnsureCreated();
            context.Database.Migrate();

            if (context.Clientes.Any()) return;

            var cliente = new Cliente { Nombre = "Carlos Pérez", Ciudad = "Bogotá" };

            var cuentaAhorros = new Cuenta { NumeroCuenta = "AH-1001", Tipo = Domain.Enums.TipoCuenta.Ahorros, CiudadOrigen = "Bogotá" };
            var cuentaCorriente = new Cuenta { NumeroCuenta = "CO-2001", Tipo = Domain.Enums.TipoCuenta.Corriente, CiudadOrigen = "Bogotá" };

            cuentaAhorros.Consignar(1500000);
            cuentaCorriente.Consignar(500000);

            cuentaAhorros.Retirar(200000, "Medellín");

            cliente.Cuentas.Add(cuentaAhorros);
            cliente.Cuentas.Add(cuentaCorriente);

            context.Clientes.Add(cliente);
            context.SaveChanges();
        }
    }
}
