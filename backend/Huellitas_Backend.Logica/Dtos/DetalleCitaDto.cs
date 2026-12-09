namespace Huellitas_Backend.Logica.Dtos;

public class DetalleCitaDto
{
    public int Id { get; set; }
    public int ServicioId { get; set; }
    public string ServicioNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}