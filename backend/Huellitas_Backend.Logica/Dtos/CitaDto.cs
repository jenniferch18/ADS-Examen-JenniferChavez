namespace Huellitas_Backend.Logica.Dtos;

public class CitaDto
{
    public int Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public decimal Total { get; set; }
    public int MascotaId { get; set; }
    public string MascotaNombre { get; set; } = string.Empty;
    public string DuenoNombre { get; set; } = string.Empty;
    public int VeterinarioId { get; set; }
    public string VeterinarioNombre { get; set; } = string.Empty;
    public List<DetalleCitaDto> Detalles { get; set; } = new();
}