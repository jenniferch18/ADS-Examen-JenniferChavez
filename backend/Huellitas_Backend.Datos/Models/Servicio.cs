namespace Huellitas_Backend.Datos.Models;

public class Servicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int DuracionMinutos { get; set; }
    public ICollection<DetalleCita> Detalles { get; set; } = new List<DetalleCita>();
}