using Huellitas_Backend.Datos;
using Huellitas_Backend.Logica.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Logica.Services;

public class ReporteService : IReporteService
{
    private readonly AppDbContext _context;

    public ReporteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ReporteCitasDiaDto> CitasDelDiaAsync(DateTime fecha)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1);

        var citas = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota).ThenInclude(m => m!.Dueno)
            .Include(c => c.Veterinario)
            .Include(c => c.Detalles).ThenInclude(d => d.Servicio)
            .Where(c => c.FechaHora >= inicio && c.FechaHora < fin)
            .OrderBy(c => c.FechaHora)
            .ToListAsync();

        var lineas = citas.Select(c => new ReporteCitaLineaDto
        {
            CitaId = c.Id,
            Hora = c.FechaHora.ToString("HH:mm"),
            Mascota = c.Mascota != null ? c.Mascota.Nombre : string.Empty,
            Dueno = c.Mascota?.Dueno != null ? $"{c.Mascota.Dueno.Nombre} {c.Mascota.Dueno.Apellido}" : string.Empty,
            Veterinario = c.Veterinario != null ? $"{c.Veterinario.Nombre} {c.Veterinario.Apellido}" : string.Empty,
            Servicios = string.Join(", ", c.Detalles.Select(d => d.Servicio != null ? d.Servicio.Nombre : string.Empty)),
            Estado = c.Estado,
            Total = c.Total
        }).ToList();

        return new ReporteCitasDiaDto
        {
            Fecha = inicio,
            TotalCitas = lineas.Count,
            TotalIngresos = citas.Where(c => c.Estado != "Cancelada").Sum(c => c.Total),
            Citas = lineas
        };
    }

    public async Task<ResumenDto> ObtenerResumenAsync()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);

        return new ResumenDto
        {
            TotalDuenos = await _context.Duenos.CountAsync(),
            TotalMascotas = await _context.Mascotas.CountAsync(),
            TotalVeterinarios = await _context.Veterinarios.CountAsync(),
            TotalServicios = await _context.Servicios.CountAsync(),
            CitasHoy = await _context.Citas.CountAsync(c =>
                c.FechaHora >= hoy && c.FechaHora < manana && c.Estado != "Cancelada"),
            CitasProgramadas = await _context.Citas.CountAsync(c => c.Estado == "Programada"),
            IngresosCompletadas = await _context.Citas
                .Where(c => c.Estado == "Completada")
                .SumAsync(c => (decimal?)c.Total) ?? 0
        };
    }
}