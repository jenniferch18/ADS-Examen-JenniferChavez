namespace Huellitas_Backend.Datos.Models;

public class Cita
{
    public int Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = "Programada";
    public string? Observaciones { get; set; }
    public decimal Total { get; set; }
    public int MascotaId { get; set; }
    public Mascota? Mascota { get; set; }
    public int VeterinarioId { get; set; }
    public Veterinario? Veterinario { get; set; }
    public ICollection<DetalleCita> Detalles { get; set; } = new List<DetalleCita>();
}