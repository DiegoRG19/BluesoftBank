namespace BluesoftBankApi.Application.Interfaces
{
    public interface IReporteService
    {
        Task<IEnumerable<object>> ClientesMasActivosAsync(int mes, int anio);
        Task<IEnumerable<object>> RetirosFueraCiudadAsync(decimal montoMinimo);
    }
}
