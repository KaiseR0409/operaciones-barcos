using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperacionesBarcos.Api.Data;
using OperacionesBarcos.Api.Dtos;
using OperacionesBarcos.Api.Models;

namespace OperacionesBarcos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TiposOperacionController : ControllerBase
{
    private readonly AppDbContext _context;

    public TiposOperacionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TiposOperacion>>> GetTiposOperacion()
    {
        return await _context.TiposOperacion
            .Include(tipoOperacion => tipoOperacion.Operacions)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TiposOperacion>> GetTipoOperacion(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var tipoOperacion = await _context.TiposOperacion.FindAsync(id);

        if (tipoOperacion == null)
            return NotFound();

        return tipoOperacion;
    }

    [HttpPost]
    public async Task<ActionResult<TiposOperacion>> CreateTipoOperacion(CreateTipoOperacionDto dto)
    {
        dto.Nombre = dto.Nombre.Trim();
        dto.Descripcion = dto.Descripcion?.Trim();

        var existeTipoOperacion = await _context.TiposOperacion
            .AnyAsync(tipoOperacion => tipoOperacion.Nombre == dto.Nombre);

        if (existeTipoOperacion)
            return Conflict("Ya existe un tipo de operacion con ese nombre.");

        var tipoOperacion = new TiposOperacion
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };

        _context.TiposOperacion.Add(tipoOperacion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTipoOperacion), new { id = tipoOperacion.IdTipoOperacion }, tipoOperacion);
    }
}
