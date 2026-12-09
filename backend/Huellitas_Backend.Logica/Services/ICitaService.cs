using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface ICitaService
{
    Task<List<CitaDto>> ObtenerTodasAsync(DateTime? fecha, int? veterinarioId, string? estado);
    Task<CitaDto> ObtenerPorIdAsync(int id);
    Task<CitaDto> CrearAsync(GuardarCitaDto dto);
    Task<CitaDto> ActualizarAsync(int id, GuardarCitaDto dto);
    Task EliminarAsync(int id);
}