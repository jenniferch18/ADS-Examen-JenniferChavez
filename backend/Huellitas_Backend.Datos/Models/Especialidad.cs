namespace Huellitas_Backend.Datos.Models;

public class Especialidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public ICollection<Veterinario> Veterinarios { get; set; } = new List<Veterinario>();
}