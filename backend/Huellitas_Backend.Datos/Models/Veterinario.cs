namespace Huellitas_Backend.Datos.Models;

public class Veterinario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public int EspecialidadId { get; set; }
    public Especialidad? Especialidad { get; set; }
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}