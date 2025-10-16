using System.ComponentModel.DataAnnotations;

namespace BluesoftBankApi.API.DTOs.Requests
{
    public class ConsignarRequest
    {
        [Required(ErrorMessage = "El ID de la cuenta es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la cuenta debe ser un número positivo")]
        public int CuentaId { get; set; }

        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal Valor { get; set; }
    }
}
