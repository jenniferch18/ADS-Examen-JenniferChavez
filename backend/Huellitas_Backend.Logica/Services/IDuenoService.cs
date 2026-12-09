using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IDuenoService
{
    Task<List<DuenoDto>> ObtenerTodosAsync(string? buscar);
    Task<DuenoDto> ObtenerPorIdAsync(int id);
    Task<DuenoDto> CrearAsync(GuardarDuenoDto dto);
    Task<DuenoDto> ActualizarAsync(int id, GuardarDuenoDto dto);
    Task EliminarAsync(int id);
}