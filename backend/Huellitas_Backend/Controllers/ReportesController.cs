using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Services;
using Microsoft.AspNetCore.Mvc;

namespace Huellitas_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _service;

    public ReportesController(IReporteService service)
    {
        _service = service;
    }

    [HttpGet("citas-del-dia")]
    public async Task<ActionResult<ReporteCitasDiaDto>> CitasDelDia([FromQuery] DateTime? fecha)
    {
        return Ok(await _service.CitasDelDiaAsync(fecha ?? DateTime.Today));
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<ResumenDto>> Resumen()
    {
        return Ok(await _service.ObtenerResumenAsync());
    }
}