using System.ComponentModel.DataAnnotations;

namespace BluesoftBankApi.API.DTOs.Requests
{
    public class ReporteClientesActivosRequest
    {
        [Range(1, 12, ErrorMessage = "El mes debe estar entre 1 y 12")]
        public int Mes { get; set; }

        [Range(2020, 2030, ErrorMessage = "El año debe estar entre 2020 y 2030")]
        public int Anio { get; set; }
    }

    public class ReporteRetirosFueraCiudadRequest
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto mínimo debe ser mayor a 0")]
        public decimal MontoMinimo { get; set; } = 1000000;
    }
}
