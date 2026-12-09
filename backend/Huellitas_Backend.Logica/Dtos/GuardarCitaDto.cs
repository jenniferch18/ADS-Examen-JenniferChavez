using System.ComponentModel.DataAnnotations;

namespace Huellitas_Backend.Logica.Dtos;

public class GuardarCitaDto
{
    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    public DateTime FechaHora { get; set; }

    [RegularExpression("^(Programada|Completada|Cancelada)$",
        ErrorMessage = "El estado debe ser Programada, Completada o Cancelada.")]
    public string Estado { get; set; } = "Programada";

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres.")]
    public string? Observaciones { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota.")]
    public int MascotaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un veterinario.")]
    public int VeterinarioId { get; set; }

    [Required(ErrorMessage = "Debe agregar al menos un servicio.")]
    [MinLength(1, ErrorMessage = "Debe agregar al menos un servicio.")]
    public List<GuardarDetalleCitaDto> Detalles { get; set; } = new();
}