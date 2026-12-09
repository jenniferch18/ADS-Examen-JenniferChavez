using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Huellitas_Backend.Datos.Mappings;

public class MascotaConfiguration : IEntityTypeConfiguration<Mascota>
{
    public void Configure(EntityTypeBuilder<Mascota> b)
    {
        b.ToTable("Mascotas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
        b.Property(x => x.Especie).IsRequired().HasMaxLength(50);
        b.Property(x => x.Raza).HasMaxLength(80);
        b.Property(x => x.Peso).HasColumnType("decimal(6,2)");
        b.HasOne(x => x.Dueno).WithMany(d => d.Mascotas)
            .HasForeignKey(x => x.DuenoId).OnDelete(DeleteBehavior.Restrict);
    }
}