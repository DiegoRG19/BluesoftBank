namespace BluesoftBankApi.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
    }
}
