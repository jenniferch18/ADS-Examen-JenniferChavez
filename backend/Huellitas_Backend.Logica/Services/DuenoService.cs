using Huellitas_Backend.Datos;
using Huellitas_Backend.Datos.Models;
using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class DuenoService : IDuenoService
{
    private readonly AppDbContext _context;

    public DuenoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DuenoDto>> ObtenerTodosAsync(string? buscar)
    {
        var consulta = _context.Duenos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(d =>
                d.Nombre.Contains(texto) ||
                d.Apellido.Contains(texto) ||
                d.Telefono.Contains(texto));
        }

        var lista = await consulta
            .OrderBy(d => d.Apellido)
            .ThenBy(d => d.Nombre)
            .ToListAsync();

        return lista.Select(Mapear).ToList();
    }

    public async Task<DuenoDto> ObtenerPorIdAsync(int id)
    {
        var dueno = await _context.Duenos.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        if (dueno == null)
            throw new NotFoundException($"No se encontró el dueño con id {id}.");

        return Mapear(dueno);
    }

    public async Task<DuenoDto> CrearAsync(GuardarDuenoDto dto)
    {
        var dueno = new Dueno
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Telefono = dto.Telefono.Trim(),
            Correo = dto.Correo?.Trim(),
            Direccion = dto.Direccion?.Trim()
        };

        _context.Duenos.Add(dueno);
        await _context.SaveChangesAsync();
        return Mapear(dueno);
    }

    public async Task<DuenoDto> ActualizarAsync(int id, GuardarDuenoDto dto)
    {
        var dueno = await _context.Duenos.FirstOrDefaultAsync(d => d.Id == id);
        if (dueno == null)
            throw new NotFoundException($"No se encontró el dueño con id {id}.");

        dueno.Nombre = dto.Nombre.Trim();
        dueno.Apellido = dto.Apellido.Trim();
        dueno.Telefono = dto.Telefono.Trim();
        dueno.Correo = dto.Correo?.Trim();
        dueno.Direccion = dto.Direccion?.Trim();

        await _context.SaveChangesAsync();
        return Mapear(dueno);
    }

    public async Task EliminarAsync(int id)
    {
        var dueno = await _context.Duenos.FirstOrDefaultAsync(d => d.Id == id);
        if (dueno == null)
            throw new NotFoundException($"No se encontró el dueño con id {id}.");

        var tieneMascotas = await _context.Mascotas.AnyAsync(m => m.DuenoId == id);
        if (tieneMascotas)
            throw new BadRequestException("No se puede eliminar un dueño que tiene mascotas registradas.");

        _context.Duenos.Remove(dueno);
        await _context.SaveChangesAsync();
    }

    private static DuenoDto Mapear(Dueno d) => new()
    {
        Id = d.Id,
        Nombre = d.Nombre,
        Apellido = d.Apellido,
        Telefono = d.Telefono,
        Correo = d.Correo,
        Direccion = d.Direccion
    };
}