using System.ComponentModel.DataAnnotations;

namespace BluesoftBankApi.API.DTOs.Requests
{
    public class RetirarRequest
    {
        [Required(ErrorMessage = "El ID de la cuenta es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la cuenta debe ser un número positivo")]
        public int CuentaId { get; set; }

        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El valor debe ser mayor a 0")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "La ciudad debe tener entre 2 y 100 caracteres")]
        public string Ciudad { get; set; } = string.Empty;
    }
}
