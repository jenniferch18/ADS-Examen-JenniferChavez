namespace Huellitas_Backend.Logica.Dtos;

public class VeterinarioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public int EspecialidadId { get; set; }
    public string EspecialidadNombre { get; set; } = string.Empty;
}