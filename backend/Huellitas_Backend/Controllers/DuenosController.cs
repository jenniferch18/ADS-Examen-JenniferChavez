using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Services;
using Microsoft.AspNetCore.Mvc;

namespace Huellitas_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DuenosController : ControllerBase
{
    private readonly IDuenoService _service;

    public DuenosController(IDuenoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<DuenoDto>>> Get([FromQuery] string? buscar)
    {
        return Ok(await _service.ObtenerTodosAsync(buscar));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DuenoDto>> GetPorId(int id)
    {
        return Ok(await _service.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<DuenoDto>> Post(GuardarDuenoDto dto)
    {
        var creado = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DuenoDto>> Put(int id, GuardarDuenoDto dto)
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