using Huellitas_Backend.Logica.Dtos;
using Huellitas_Backend.Logica.Services;
using Microsoft.AspNetCore.Mvc;

namespace Huellitas_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeterinariosController : ControllerBase
{
    private readonly IVeterinarioService _service;

    public VeterinariosController(IVeterinarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<VeterinarioDto>>> Get([FromQuery] string? buscar)
    {
        return Ok(await _service.ObtenerTodosAsync(buscar));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinarioDto>> GetPorId(int id)
    {
        return Ok(await _service.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<VeterinarioDto>> Post(GuardarVeterinarioDto dto)
    {
        var creado = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VeterinarioDto>> Put(int id, GuardarVeterinarioDto dto)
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