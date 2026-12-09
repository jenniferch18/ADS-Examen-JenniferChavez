using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dueno> Duenos => Set<Dueno>();
    public DbSet<Mascota> Mascotas => Set<Mascota>();
    public DbSet<Especialidad> Especialidades => Set<Especialidad>();
    public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<DetalleCita> DetallesCita => Set<DetalleCita>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.Sembrar();
    }
}