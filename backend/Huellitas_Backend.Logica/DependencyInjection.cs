using Huellitas_Backend.Logica.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Huellitas_Backend.Logica;

public static class DependencyInjection
{
    public static IServiceCollection AddLogica(this IServiceCollection services)
    {
        services.AddScoped<IDuenoService, DuenoService>();
        services.AddScoped<IMascotaService, MascotaService>();
        services.AddScoped<IEspecialidadService, EspecialidadService>();
        services.AddScoped<IVeterinarioService, VeterinarioService>();
        services.AddScoped<IServicioService, ServicioService>();
        services.AddScoped<ICitaService, CitaService>();
        services.AddScoped<IReporteService, ReporteService>();
        return services;
    }
}