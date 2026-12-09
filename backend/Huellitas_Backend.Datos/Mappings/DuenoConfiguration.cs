using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Huellitas_Backend.Datos.Mappings;

public class DuenoConfiguration : IEntityTypeConfiguration<Dueno>
{
    public void Configure(EntityTypeBuilder<Dueno> b)
    {
        b.ToTable("Duenos");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
        b.Property(x => x.Apellido).IsRequired().HasMaxLength(100);
        b.Property(x => x.Telefono).IsRequired().HasMaxLength(20);
        b.Property(x => x.Correo).HasMaxLength(150);
        b.Property(x => x.Direccion).HasMaxLength(250);
    }
}