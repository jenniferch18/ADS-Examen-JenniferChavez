using Huellitas_Backend.Datos;
using Huellitas_Backend.Datos.Models;
using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class VeterinarioService : IVeterinarioService
{
    private readonly AppDbContext _context;

    public VeterinarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VeterinarioDto>> ObtenerTodosAsync(string? buscar)
    {
        var consulta = _context.Veterinarios
            .AsNoTracking()
            .Include(v => v.Especialidad)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(v =>
                v.Nombre.Contains(texto) ||
                v.Apellido.Contains(texto) ||
                (v.Especialidad != null && v.Especialidad.Nombre.Contains(texto)));
        }

        var lista = await consulta
            .OrderBy(v => v.Apellido)
            .ThenBy(v => v.Nombre)
            .ToListAsync();

        return lista.Select(Mapear).ToList();
    }

    public async Task<VeterinarioDto> ObtenerPorIdAsync(int id)
    {
        var veterinario = await _context.Veterinarios
            .AsNoTracking()
            .Include(v => v.Especialidad)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinario == null)
            throw new NotFoundException($"No se encontró el veterinario con id {id}.");

        return Mapear(veterinario);
    }

    public async Task<VeterinarioDto> CrearAsync(GuardarVeterinarioDto dto)
    {
        await ValidarEspecialidad(dto.EspecialidadId);

        var veterinario = new Veterinario
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Telefono = dto.Telefono.Trim(),
            Correo = dto.Correo?.Trim(),
            EspecialidadId = dto.EspecialidadId
        };

        _context.Veterinarios.Add(veterinario);
        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(veterinario.Id);
    }

    public async Task<VeterinarioDto> ActualizarAsync(int id, GuardarVeterinarioDto dto)
    {
        var veterinario = await _context.Veterinarios.FirstOrDefaultAsync(v => v.Id == id);
        if (veterinario == null)
            throw new NotFoundException($"No se encontró el veterinario con id {id}.");

        await ValidarEspecialidad(dto.EspecialidadId);

        veterinario.Nombre = dto.Nombre.Trim();
        veterinario.Apellido = dto.Apellido.Trim();
        veterinario.Telefono = dto.Telefono.Trim();
        veterinario.Correo = dto.Correo?.Trim();
        veterinario.EspecialidadId = dto.EspecialidadId;

        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var veterinario = await _context.Veterinarios.FirstOrDefaultAsync(v => v.Id == id);
        if (veterinario == null)
            throw new NotFoundException($"No se encontró el veterinario con id {id}.");

        var tieneCitas = await _context.Citas.AnyAsync(c => c.VeterinarioId == id);
        if (tieneCitas)
            throw new BadRequestException("No se puede eliminar un veterinario que tiene citas registradas.");

        _context.Veterinarios.Remove(veterinario);
        await _context.SaveChangesAsync();
    }

    private async Task ValidarEspecialidad(int especialidadId)
    {
        var existe = await _context.Especialidades.AnyAsync(e => e.Id == especialidadId);
        if (!existe)
            throw new NotFoundException("La especialidad indicada no existe.");
    }

    private static VeterinarioDto Mapear(Veterinario v) => new()
    {
        Id = v.Id,
        Nombre = v.Nombre,
        Apellido = v.Apellido,
        Telefono = v.Telefono,
        Correo = v.Correo,
        EspecialidadId = v.EspecialidadId,
        EspecialidadNombre = v.Especialidad != null ? v.Especialidad.Nombre : string.Empty
    };
}