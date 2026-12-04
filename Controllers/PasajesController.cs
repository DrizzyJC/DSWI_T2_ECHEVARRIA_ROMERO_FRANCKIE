using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Data;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Controllers;

[ApiController, Route("api/[controller]")]
public sealed class PasajesController(PasajesRepository repo) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<PasajeDto>>> GetPasajes() => Ok(await repo.ListarAsync());
    [HttpGet("pasajeros")] public async Task<ActionResult<IEnumerable<PasajeroDto>>> GetPasajeros() => Ok(await repo.PasajerosAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<PasajeDto>> GetPasajePorId(int id)
    { var item = await repo.ObtenerAsync(id); return item is null ? NotFound() : Ok(item); }
    [HttpPut("{id:int}")] public async Task<ActionResult<string>> ActualizarPasaje(int id, ActualizarPasajeDto item)
    { if (!await repo.ActualizarAsync(id, item)) return NotFound($"No existe el pasaje {id}."); return Ok($"Pasaje {id} actualizado correctamente."); }
}
