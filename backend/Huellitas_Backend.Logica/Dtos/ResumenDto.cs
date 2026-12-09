namespace Huellitas_Backend.Logica.Dtos;

public class ResumenDto
{
    public int TotalDuenos { get; set; }
    public int TotalMascotas { get; set; }
    public int TotalVeterinarios { get; set; }
    public int TotalServicios { get; set; }
    public int CitasHoy { get; set; }
    public int CitasProgramadas { get; set; }
    public decimal IngresosCompletadas { get; set; }
}