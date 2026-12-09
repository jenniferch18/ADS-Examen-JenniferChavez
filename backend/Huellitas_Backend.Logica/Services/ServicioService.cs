using Huellitas_Backend.Datos;
using Huellitas_Backend.Datos.Models;
using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class ServicioService : IServicioService
{
    private readonly AppDbContext _context;

    public ServicioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ServicioDto>> ObtenerTodosAsync(string? buscar)
    {
        var consulta = _context.Servicios.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(s =>
                s.Nombre.Contains(texto) ||
                (s.Descripcion != null && s.Descripcion.Contains(texto)));
        }

        var lista = await consulta.OrderBy(s => s.Nombre).ToListAsync();
        return lista.Select(Mapear).ToList();
    }

    public async Task<ServicioDto> ObtenerPorIdAsync(int id)
    {
        var servicio = await _context.Servicios.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (servicio == null)
            throw new NotFoundException($"No se encontró el servicio con id {id}.");

        return Mapear(servicio);
    }

    public async Task<ServicioDto> CrearAsync(GuardarServicioDto dto)
    {
        var servicio = new Servicio
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion?.Trim(),
            Precio = dto.Precio,
            DuracionMinutos = dto.DuracionMinutos
        };

        _context.Servicios.Add(servicio);
        await _context.SaveChangesAsync();
        return Mapear(servicio);
    }

    public async Task<ServicioDto> ActualizarAsync(int id, GuardarServicioDto dto)
    {
        var servicio = await _context.Servicios.FirstOrDefaultAsync(s => s.Id == id);
        if (servicio == null)
            throw new NotFoundException($"No se encontró el servicio con id {id}.");

        servicio.Nombre = dto.Nombre.Trim();
        servicio.Descripcion = dto.Descripcion?.Trim();
        servicio.Precio = dto.Precio;
        servicio.DuracionMinutos = dto.DuracionMinutos;

        await _context.SaveChangesAsync();
        return Mapear(servicio);
    }

    public async Task EliminarAsync(int id)
    {
        var servicio = await _context.Servicios.FirstOrDefaultAsync(s => s.Id == id);
        if (servicio == null)
            throw new NotFoundException($"No se encontró el servicio con id {id}.");

        var estaEnUso = await _context.DetallesCita.AnyAsync(d => d.ServicioId == id);
        if (estaEnUso)
            throw new BadRequestException("No se puede eliminar un servicio que está en citas registradas.");

        _context.Servicios.Remove(servicio);
        await _context.SaveChangesAsync();
    }

    private static ServicioDto Mapear(Servicio s) => new()
    {
        Id = s.Id,
        Nombre = s.Nombre,
        Descripcion = s.Descripcion,
        Precio = s.Precio,
        DuracionMinutos = s.DuracionMinutos
    };
}