namespace BluesoftBankApi.API.DTOs.Responses
{
    public class MovimientoResponse
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime Fecha { get; set; }
        public string Ciudad { get; set; } = string.Empty;
        public int CuentaId { get; set; }
    }
}
