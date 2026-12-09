using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IServicioService
{
    Task<List<ServicioDto>> ObtenerTodosAsync(string? buscar);
    Task<ServicioDto> ObtenerPorIdAsync(int id);
    Task<ServicioDto> CrearAsync(GuardarServicioDto dto);
    Task<ServicioDto> ActualizarAsync(int id, GuardarServicioDto dto);
    Task EliminarAsync(int id);
}