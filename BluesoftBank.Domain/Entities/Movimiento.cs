namespace BluesoftBankApi.Domain.Entities
{
    public class Movimiento
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime Fecha { get; set; }
        public string Ciudad { get; set; } = string.Empty;
        public int CuentaId { get; set; }
        public Cuenta? Cuenta { get; set; }
    }
}
