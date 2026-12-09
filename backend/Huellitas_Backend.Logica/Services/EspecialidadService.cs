using Huellitas_Backend.Datos;
using Huellitas_Backend.Logica.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class EspecialidadService : IEspecialidadService
{
    private readonly AppDbContext _context;

    public EspecialidadService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EspecialidadDto>> ObtenerTodasAsync()
    {
        return await _context.Especialidades
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Select(e => new EspecialidadDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion
            })
            .ToListAsync();
    }
}