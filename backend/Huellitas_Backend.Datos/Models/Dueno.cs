namespace Huellitas_Backend.Datos.Models;

public class Dueno
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}