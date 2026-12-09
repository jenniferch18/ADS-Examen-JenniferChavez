using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Huellitas_Backend.Datos.Mappings;

public class CitaConfiguration : IEntityTypeConfiguration<Cita>
{
    public void Configure(EntityTypeBuilder<Cita> b)
    {
        b.ToTable("Citas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        b.Property(x => x.Observaciones).HasMaxLength(500);
        b.Property(x => x.Total).HasColumnType("decimal(10,2)");
        b.HasOne(x => x.Mascota).WithMany(m => m.Citas)
            .HasForeignKey(x => x.MascotaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Veterinario).WithMany(v => v.Citas)
            .HasForeignKey(x => x.VeterinarioId).OnDelete(DeleteBehavior.Restrict);
    }
}