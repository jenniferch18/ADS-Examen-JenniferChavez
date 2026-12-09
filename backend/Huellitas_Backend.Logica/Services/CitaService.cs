using Huellitas_Backend.Datos;
using Huellitas_Backend.Datos.Models;
using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class CitaService : ICitaService
{
    private readonly AppDbContext _context;

    public CitaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CitaDto>> ObtenerTodasAsync(DateTime? fecha, int? veterinarioId, string? estado)
    {
        var consulta = ConsultaBase();

        if (fecha.HasValue)
        {
            var inicio = fecha.Value.Date;
            var fin = inicio.AddDays(1);
            consulta = consulta.Where(c => c.FechaHora >= inicio && c.FechaHora < fin);
        }

        if (veterinarioId.HasValue)
            consulta = consulta.Where(c => c.VeterinarioId == veterinarioId.Value);

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var texto = estado.Trim();
            consulta = consulta.Where(c => c.Estado == texto);
        }

        var lista = await consulta.OrderBy(c => c.FechaHora).ToListAsync();
        return lista.Select(Mapear).ToList();
    }

    public async Task<CitaDto> ObtenerPorIdAsync(int id)
    {
        var cita = await ConsultaBase().FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null)
            throw new NotFoundException($"No se encontró la cita con id {id}.");

        return Mapear(cita);
    }

    public async Task<CitaDto> CrearAsync(GuardarCitaDto dto)
    {
        if (dto.FechaHora < DateTime.Now)
            throw new BadRequestException("La fecha de la cita no puede estar en el pasado.");

        await ValidarMascotaYVeterinario(dto);
        var (detalles, total, minutos) = await ConstruirDetalles(dto);
        await ValidarHorario(dto.VeterinarioId, dto.FechaHora, minutos, 0);

        var cita = new Cita
        {
            FechaHora = dto.FechaHora,
            Estado = dto.Estado,
            Observaciones = dto.Observaciones?.Trim(),
            Total = total,
            MascotaId = dto.MascotaId,
            VeterinarioId = dto.VeterinarioId,
            Detalles = detalles
        };

        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(cita.Id);
    }

    public async Task<CitaDto> ActualizarAsync(int id, GuardarCitaDto dto)
    {
        var cita = await _context.Citas.Include(c => c.Detalles).FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null)
            throw new NotFoundException($"No se encontró la cita con id {id}.");

        if (dto.FechaHora != cita.FechaHora && dto.FechaHora < DateTime.Now)
            throw new BadRequestException("La fecha de la cita no puede estar en el pasado.");

        await ValidarMascotaYVeterinario(dto);
        var (detalles, total, minutos) = await ConstruirDetalles(dto);

        if (dto.Estado != "Cancelada")
            await ValidarHorario(dto.VeterinarioId, dto.FechaHora, minutos, id);

        _context.DetallesCita.RemoveRange(cita.Detalles);
        foreach (var detalle in detalles)
        {
            detalle.CitaId = cita.Id;
            _context.DetallesCita.Add(detalle);
        }

        cita.FechaHora = dto.FechaHora;
        cita.Estado = dto.Estado;
        cita.Observaciones = dto.Observaciones?.Trim();
        cita.Total = total;
        cita.MascotaId = dto.MascotaId;
        cita.VeterinarioId = dto.VeterinarioId;

        await _context.SaveChangesAsync();
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var cita = await _context.Citas.FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null)
            throw new NotFoundException($"No se encontró la cita con id {id}.");

        if (cita.Estado == "Completada")
            throw new BadRequestException("No se puede eliminar una cita completada.");

        _context.Citas.Remove(cita);
        await _context.SaveChangesAsync();
    }

    private IQueryable<Cita> ConsultaBase()
    {
        return _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota).ThenInclude(m => m!.Dueno)
            .Include(c => c.Veterinario)
            .Include(c => c.Detalles).ThenInclude(d => d.Servicio);
    }

    private async Task ValidarMascotaYVeterinario(GuardarCitaDto dto)
    {
        var mascotaExiste = await _context.Mascotas.AnyAsync(m => m.Id == dto.MascotaId);
        if (!mascotaExiste)
            throw new NotFoundException("La mascota indicada no existe.");

        var veterinarioExiste = await _context.Veterinarios.AnyAsync(v => v.Id == dto.VeterinarioId);
        if (!veterinarioExiste)
            throw new NotFoundException("El veterinario indicado no existe.");
    }

    private async Task<(List<DetalleCita> Detalles, decimal Total, int Minutos)> ConstruirDetalles(GuardarCitaDto dto)
    {
        if (dto.Detalles == null || dto.Detalles.Count == 0)
            throw new BadRequestException("Debe agregar al menos un servicio.");

        var grupos = dto.Detalles
            .GroupBy(d => d.ServicioId)
            .Select(g => new { ServicioId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
            .ToList();

        var ids = grupos.Select(g => g.ServicioId).ToList();
        var servicios = await _context.Servicios
            .AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .ToListAsync();

        if (servicios.Count != ids.Count)
            throw new NotFoundException("Uno o más servicios indicados no existen.");

        var detalles = new List<DetalleCita>();
        decimal total = 0;
        int minutos = 0;

        foreach (var grupo in grupos)
        {
            var servicio = servicios.First(s => s.Id == grupo.ServicioId);
            var subtotal = servicio.Precio * grupo.Cantidad;

            detalles.Add(new DetalleCita
            {
                ServicioId = servicio.Id,
                Cantidad = grupo.Cantidad,
                PrecioUnitario = servicio.Precio,
                Subtotal = subtotal
            });

            total += subtotal;
            minutos += servicio.DuracionMinutos * grupo.Cantidad;
        }

        return (detalles, total, minutos);
    }

    private async Task ValidarHorario(int veterinarioId, DateTime inicio, int minutos, int citaIdExcluir)
    {
        var fin = inicio.AddMinutes(minutos);
        var desde = inicio.Date.AddDays(-1);
        var hasta = inicio.Date.AddDays(2);

        var citas = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Detalles).ThenInclude(d => d.Servicio)
            .Where(c => c.VeterinarioId == veterinarioId
                        && c.Estado != "Cancelada"
                        && c.Id != citaIdExcluir
                        && c.FechaHora >= desde
                        && c.FechaHora < hasta)
            .ToListAsync();

        foreach (var c in citas)
        {
            var duracion = c.Detalles.Sum(d => (d.Servicio?.DuracionMinutos ?? 0) * d.Cantidad);
            if (duracion <= 0)
                duracion = 30;

            var citaInicio = c.FechaHora;
            var citaFin = citaInicio.AddMinutes(duracion);

            if (inicio < citaFin && fin > citaInicio)
                throw new BadRequestException("El veterinario ya tiene una cita en ese horario.");
        }
    }

    private static CitaDto Mapear(Cita c) => new()
    {
        Id = c.Id,
        FechaHora = c.FechaHora,
        Estado = c.Estado,
        Observaciones = c.Observaciones,
        Total = c.Total,
        MascotaId = c.MascotaId,
        MascotaNombre = c.Mascota != null ? c.Mascota.Nombre : string.Empty,
        DuenoNombre = c.Mascota?.Dueno != null ? $"{c.Mascota.Dueno.Nombre} {c.Mascota.Dueno.Apellido}" : string.Empty,
        VeterinarioId = c.VeterinarioId,
        VeterinarioNombre = c.Veterinario != null ? $"{c.Veterinario.Nombre} {c.Veterinario.Apellido}" : string.Empty,
        Detalles = c.Detalles.Select(d => new DetalleCitaDto
        {
            Id = d.Id,
            ServicioId = d.ServicioId,
            ServicioNombre = d.Servicio != null ? d.Servicio.Nombre : string.Empty,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList()
    };
}