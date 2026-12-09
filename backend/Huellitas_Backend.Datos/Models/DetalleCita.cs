namespace Huellitas_Backend.Datos.Models;

public class DetalleCita
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public Cita? Cita { get; set; }
    public int ServicioId { get; set; }
    public Servicio? Servicio { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}