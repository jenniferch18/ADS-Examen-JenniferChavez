using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Huellitas_Backend.Datos.Mappings;

public class DetalleCitaConfiguration : IEntityTypeConfiguration<DetalleCita>
{
    public void Configure(EntityTypeBuilder<DetalleCita> b)
    {
        b.ToTable("DetallesCita");
        b.HasKey(x => x.Id);
        b.Property(x => x.PrecioUnitario).HasColumnType("decimal(10,2)");
        b.Property(x => x.Subtotal).HasColumnType("decimal(10,2)");
        b.HasOne(x => x.Cita).WithMany(c => c.Detalles)
            .HasForeignKey(x => x.CitaId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Servicio).WithMany(s => s.Detalles)
            .HasForeignKey(x => x.ServicioId).OnDelete(DeleteBehavior.Restrict);
    }
}