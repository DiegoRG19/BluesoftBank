using BluesoftBankApi.Domain.Enums;

namespace BluesoftBankApi.Domain.Entities
{
    public class Cuenta
    {
        public int Id { get; set; }
        public string NumeroCuenta { get; set; } = string.Empty;
        public TipoCuenta Tipo { get; set; }
        public decimal Saldo { get; private set; }
        public string CiudadOrigen { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();

        public void Consignar(decimal valor)
        {
            if (valor <= 0) throw new InvalidOperationException("El valor debe ser positivo.");
            Saldo += valor;
            Movimientos.Add(new Movimiento { Tipo = "Consignación", Valor = valor, Fecha = DateTime.UtcNow, Ciudad = CiudadOrigen });
        }

        public void Retirar(decimal valor, string ciudad)
        {
            if (valor <= 0) throw new InvalidOperationException("El valor debe ser positivo.");
            if (Saldo - valor < 0) throw new InvalidOperationException("Saldo insuficiente.");
            Saldo -= valor;
            Movimientos.Add(new Movimiento { Tipo = "Retiro", Valor = valor, Fecha = DateTime.UtcNow, Ciudad = ciudad });
        }
    }
}
