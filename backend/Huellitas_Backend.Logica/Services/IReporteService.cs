using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IReporteService
{
    Task<ReporteCitasDiaDto> CitasDelDiaAsync(DateTime fecha);
    Task<ResumenDto> ObtenerResumenAsync();
}