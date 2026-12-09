namespace Huellitas_Backend.Logica.Dtos;

public class ReporteCitaLineaDto
{
    public int CitaId { get; set; }
    public string Hora { get; set; } = string.Empty;
    public string Mascota { get; set; } = string.Empty;
    public string Dueno { get; set; } = string.Empty;
    public string Veterinario { get; set; } = string.Empty;
    public string Servicios { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
}