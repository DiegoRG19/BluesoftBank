namespace BluesoftBankApi.API.DTOs.Responses
{
    public class ClienteActivoResponse
    {
        public string Cliente { get; set; } = string.Empty;
        public int Transacciones { get; set; }
    }

    public class RetiroFueraCiudadResponse
    {
        public string Cliente { get; set; } = string.Empty;
        public decimal TotalRetiros { get; set; }
    }
}
