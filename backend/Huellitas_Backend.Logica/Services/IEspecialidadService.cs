using Huellitas_Backend.Logica.Dtos;

namespace Huellitas_Backend.Logica.Services;

public interface IEspecialidadService
{
    Task<List<EspecialidadDto>> ObtenerTodasAsync();
}