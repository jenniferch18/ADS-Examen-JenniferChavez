using System.ComponentModel.DataAnnotations;

namespace Huellitas_Backend.Logica.Dtos;

public class GuardarDetalleCitaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio.")]
    public int ServicioId { get; set; }

    [Range(1, 20, ErrorMessage = "La cantidad debe estar entre 1 y 20.")]
    public int Cantidad { get; set; } = 1;
}