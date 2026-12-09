using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Services;
using Microsoft.AspNetCore.Mvc;

namespace Huellitas_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MascotasController : ControllerBase
{
    private readonly IMascotaService _service;

    public MascotasController(IMascotaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<MascotaDto>>> Get([FromQuery] string? buscar)
    {
        return Ok(await _service.ObtenerTodosAsync(buscar));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MascotaDto>> GetPorId(int id)
    {
        return Ok(await _service.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<MascotaDto>> Post(GuardarMascotaDto dto)
    {
        var creada = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MascotaDto>> Put(int id, GuardarMascotaDto dto)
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