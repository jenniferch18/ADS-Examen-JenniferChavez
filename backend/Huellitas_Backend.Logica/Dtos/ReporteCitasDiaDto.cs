namespace Huellitas_Backend.Logica.Dtos;

public class ReporteCitasDiaDto
{
    public DateTime Fecha { get; set; }
    public int TotalCitas { get; set; }
    public decimal TotalIngresos { get; set; }
    public List<ReporteCitaLineaDto> Citas { get; set; } = new();
}