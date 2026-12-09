namespace Huellitas_Backend.Logica.Dtos;

public class MascotaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string? Raza { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public decimal Peso { get; set; }
    public int DuenoId { get; set; }
    public string DuenoNombre { get; set; } = string.Empty;
}