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
public class BodegaController : ControllerBase
{
    private readonly AppDbContext _context;

    public BodegaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bodega>>> GetBodegas()
    {
        return await _context.Bodegas
            .Include(bodega => bodega.IdNaveNavigation)
            .Include(bodega => bodega.Operacions)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bodega>> GetBodega(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var bodega = await _context.Bodegas.FindAsync(id);

        if (bodega == null)
            return NotFound();

        return bodega;
    }

    [HttpPost]
    public async Task<ActionResult<Bodega>> CreateBodega(CreateBodegaDto dto)
    {
        dto.Nombre = dto.Nombre.Trim();

        var naveExiste = await _context.Naves.AnyAsync(nave => nave.IdNave == dto.IdNave);

        if (!naveExiste)
            return BadRequest("La nave indicada no existe.");

        if (dto.CargaActual > dto.CargaMaxima)
            return BadRequest("La carga actual no puede superar la carga maxima.");

        var existeBodega = await _context.Bodegas.AnyAsync(bodega =>
            bodega.IdNave == dto.IdNave && bodega.Nombre == dto.Nombre);

        if (existeBodega)
            return Conflict("Ya existe una bodega con ese nombre para la nave indicada.");

        var bodega = new Bodega
        {
            IdNave = dto.IdNave,
            Nombre = dto.Nombre,
            CargaMaxima = dto.CargaMaxima,
            CargaActual = dto.CargaActual,
            Activo = dto.Activo
        };

        _context.Bodegas.Add(bodega);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBodega), new { id = bodega.IdBodega }, bodega);
    }
}
