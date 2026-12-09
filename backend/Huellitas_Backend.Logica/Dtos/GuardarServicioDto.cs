using System.ComponentModel.DataAnnotations;

namespace Huellitas_Backend.Logica.Dtos;

public class GuardarServicioDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La descripción no puede superar 300 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(0.01, 99999.99, ErrorMessage = "El precio debe estar entre 0.01 y 99999.99.")]
    public decimal Precio { get; set; }

    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos.")]
    public int DuracionMinutos { get; set; }
}