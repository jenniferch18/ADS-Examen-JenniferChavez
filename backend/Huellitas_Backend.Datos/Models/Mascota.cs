namespace Huellitas_Backend.Datos.Models;

public class Mascota
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string? Raza { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public decimal Peso { get; set; }
    public int DuenoId { get; set; }
    public Dueno? Dueno { get; set; }
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}