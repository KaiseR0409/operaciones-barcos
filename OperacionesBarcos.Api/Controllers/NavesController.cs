using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperacionesBarcos.Api.Data;
using OperacionesBarcos.Api.Models;
using OperacionesBarcos.Api.Dtos;

namespace OperacionesBarcos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NavesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NavesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Nave>>> GetNaves()
    {
        return await _context.Naves
            .Include(nave => nave.Bodegas)
            .Include(nave => nave.Formularios)
            .Include(nave => nave.Operacions)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Nave>> GetNave(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var nave = await _context.Naves.FindAsync(id);

        if (nave == null)
            return NotFound();

        return nave;
    }

    [HttpPost]
    public async Task<ActionResult<Nave>> CreateNave(CreateNaveDto dto)
    {
        dto.Patente = dto.Patente.Trim();
        dto.Nombre = dto.Nombre?.Trim();
        dto.TipoCarga = dto.TipoCarga?.Trim();

        var existePatente = await _context.Naves
            .AnyAsync(nave => nave.Patente == dto.Patente);

        if (existePatente)
            return Conflict("Ya existe una nave con esa patente.");

        var nave = new Nave
        {
            Patente = dto.Patente,
            Nombre = dto.Nombre,
            TipoCarga = dto.TipoCarga,
            TonelajeMaximo = dto.TonelajeMaximo,
            Activo = dto.Activo,
            FechaCreacion = DateTime.Now
        };

        _context.Naves.Add(nave);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNave), new { id = nave.IdNave }, nave);
    }
}
