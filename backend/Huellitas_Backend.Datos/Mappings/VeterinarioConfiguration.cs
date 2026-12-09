using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Huellitas_Backend.Datos.Mappings;

public class VeterinarioConfiguration : IEntityTypeConfiguration<Veterinario>
{
    public void Configure(EntityTypeBuilder<Veterinario> b)
    {
        b.ToTable("Veterinarios");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
        b.Property(x => x.Apellido).IsRequired().HasMaxLength(100);
        b.Property(x => x.Telefono).IsRequired().HasMaxLength(20);
        b.Property(x => x.Correo).HasMaxLength(150);
        b.HasOne(x => x.Especialidad).WithMany(e => e.Veterinarios)
            .HasForeignKey(x => x.EspecialidadId).OnDelete(DeleteBehavior.Restrict);
    }
}