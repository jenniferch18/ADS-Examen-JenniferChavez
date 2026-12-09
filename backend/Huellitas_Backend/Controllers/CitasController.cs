using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Services;
using Microsoft.AspNetCore.Mvc;

namespace Huellitas_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly ICitaService _service;

    public CitasController(ICitaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<CitaDto>>> Get(
        [FromQuery] DateTime? fecha,
        [FromQuery] int? veterinarioId,
        [FromQuery] string? estado)
    {
        return Ok(await _service.ObtenerTodasAsync(fecha, veterinarioId, estado));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CitaDto>> GetPorId(int id)
    {
        return Ok(await _service.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<CitaDto>> Post(GuardarCitaDto dto)
    {
        var creada = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CitaDto>> Put(int id, GuardarCitaDto dto)
    {
        return Ok(await _service.ActualizarAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}