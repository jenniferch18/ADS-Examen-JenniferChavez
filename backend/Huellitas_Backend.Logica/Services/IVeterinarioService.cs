using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IVeterinarioService
{
    Task<List<VeterinarioDto>> ObtenerTodosAsync(string? buscar);
    Task<VeterinarioDto> ObtenerPorIdAsync(int id);
    Task<VeterinarioDto> CrearAsync(GuardarVeterinarioDto dto);
    Task<VeterinarioDto> ActualizarAsync(int id, GuardarVeterinarioDto dto);
    Task EliminarAsync(int id);
}