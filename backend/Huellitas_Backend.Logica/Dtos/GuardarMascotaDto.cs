using System.ComponentModel.DataAnnotations;

namespace Huellitas_Backend.Logica.Dtos;

public class GuardarMascotaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie es obligatoria.")]
    [StringLength(50, ErrorMessage = "La especie no puede superar 50 caracteres.")]
    public string Especie { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "La raza no puede superar 80 caracteres.")]
    public string? Raza { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    public DateTime FechaNacimiento { get; set; }

    [Range(0.01, 999.99, ErrorMessage = "El peso debe estar entre 0.01 y 999.99.")]
    public decimal Peso { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un dueño.")]
    public int DuenoId { get; set; }
}