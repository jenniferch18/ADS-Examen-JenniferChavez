using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IMascotaService
{
    Task<List<MascotaDto>> ObtenerTodosAsync(string? buscar);
    Task<MascotaDto> ObtenerPorIdAsync(int id);
    Task<MascotaDto> CrearAsync(GuardarMascotaDto dto);
    Task<MascotaDto> ActualizarAsync(int id, GuardarMascotaDto dto);
    Task EliminarAsync(int id);
}