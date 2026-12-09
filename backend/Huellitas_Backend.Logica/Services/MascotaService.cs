using Huellitas_Backend.Datos;
using Huellitas_Backend.Datos.Models;
using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class MascotaService : IMascotaService
{
    private readonly AppDbContext _context;

    public MascotaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MascotaDto>> ObtenerTodosAsync(string? buscar)
    {
        var consulta = _context.Mascotas.AsNoTracking().Include(m => m.Dueno).AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(m =>
                m.Nombre.Contains(texto) ||
                m.Especie.Contains(texto) ||
                (m.Raza != null && m.Raza.Contains(texto)));
        }

        var lista = await consulta.OrderBy(m => m.Nombre).ToListAsync();
        return lista.Select(Mapear).ToList();
    }

    public async Task<MascotaDto> ObtenerPorIdAsync(int id)
    {
        var mascota = await _context.Mascotas
            .AsNoTracking()
            .Include(m => m.Dueno)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mascota == null)
            throw new NotFoundException($"No se encontró la mascota con id {id}.");

        return Mapear(mascota);
    }

    public async Task<MascotaDto> CrearAsync(GuardarMascotaDto dto)
    {
        await Validar(dto);

        var mascota = new Mascota
        {
            Nombre = dto.Nombre.Trim(),
            Especie = dto.Especie.Trim(),
            Raza = dto.Raza?.Trim(),
            FechaNacimiento = dto.FechaNacimiento,
            Peso = dto.Peso,
            DuenoId = dto.DuenoId
        };

        _context.Mascotas.Add(mascota);
        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(mascota.Id);
    }

    public async Task<MascotaDto> ActualizarAsync(int id, GuardarMascotaDto dto)
    {
        var mascota = await _context.Mascotas.FirstOrDefaultAsync(m => m.Id == id);
        if (mascota == null)
            throw new NotFoundException($"No se encontró la mascota con id {id}.");

        await Validar(dto);

        mascota.Nombre = dto.Nombre.Trim();
        mascota.Especie = dto.Especie.Trim();
        mascota.Raza = dto.Raza?.Trim();
        mascota.FechaNacimiento = dto.FechaNacimiento;
        mascota.Peso = dto.Peso;
        mascota.DuenoId = dto.DuenoId;

        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var mascota = await _context.Mascotas.FirstOrDefaultAsync(m => m.Id == id);
        if (mascota == null)
            throw new NotFoundException($"No se encontró la mascota con id {id}.");

        var tieneCitas = await _context.Citas.AnyAsync(c => c.MascotaId == id);
        if (tieneCitas)
            throw new BadRequestException("No se puede eliminar una mascota que tiene citas registradas.");

        _context.Mascotas.Remove(mascota);
        await _context.SaveChangesAsync();
    }

    private async Task Validar(GuardarMascotaDto dto)
    {
        if (dto.FechaNacimiento == default)
            throw new BadRequestException("La fecha de nacimiento es obligatoria.");

        if (dto.FechaNacimiento.Date > DateTime.Today)
            throw new BadRequestException("La fecha de nacimiento no puede ser futura.");

        var duenoExiste = await _context.Duenos.AnyAsync(d => d.Id == dto.DuenoId);
        if (!duenoExiste)
            throw new NotFoundException("El dueño indicado no existe.");
    }

    private static MascotaDto Mapear(Mascota m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Especie = m.Especie,
        Raza = m.Raza,
        FechaNacimiento = m.FechaNacimiento,
        Peso = m.Peso,
        DuenoId = m.DuenoId,
        DuenoNombre = m.Dueno != null ? $"{m.Dueno.Nombre} {m.Dueno.Apellido}" : string.Empty
    };
}