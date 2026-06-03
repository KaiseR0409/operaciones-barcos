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

        var nave = await _context.Naves
            .Include(nave => nave.Bodegas)
            .Include(nave => nave.Formularios)
            .Include(nave => nave.Operacions)
            .FirstOrDefaultAsync(nave => nave.IdNave == id);

        if (nave == null)
            return NotFound();

        return nave;
    }

    [HttpPost]
    public async Task<ActionResult<Nave>> CreateNave(CreateNaveDto dto)
    {
        dto.NViaje = dto.NViaje.Trim();
        dto.Nombre = dto.Nombre?.Trim();
        dto.TipoCarga = dto.TipoCarga?.Trim();

        var existeNViaje = await _context.Naves
            .AnyAsync(nave => nave.NViaje == dto.NViaje);

        if (existeNViaje)
            return Conflict("Ya existe una nave con ese numero de viaje.");

        var nave = new Nave
        {
            NViaje = dto.NViaje,
            Nombre = dto.Nombre,
            TipoCarga = dto.TipoCarga,
            TonelajeMaximo = dto.TonelajeMaximo,
            Activo = dto.Activo,
            Estado = dto.Activo ? "Activo" : "Viaje finalizado",
            FechaCreacion = DateTime.Now
        };

        _context.Naves.Add(nave);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNave), new { id = nave.IdNave }, nave);
    }

    [HttpPost("con-bodegas")]
    public async Task<ActionResult<Nave>> CreateNaveConBodegas(CreateNaveConBodegasDto dto)
    {
        dto.NViaje = dto.NViaje.Trim();
        dto.Nombre = dto.Nombre?.Trim();
        dto.TipoCarga = dto.TipoCarga?.Trim();

        if (dto.Bodegas.Count == 0)
            return BadRequest("Debe agregar al menos una bodega.");

        var nombresBodegas = dto.Bodegas
            .Select(bodega => bodega.Nombre.Trim())
            .ToList();

        if (nombresBodegas.Any(string.IsNullOrWhiteSpace))
            return BadRequest("Todas las bodegas deben tener nombre.");

        if (nombresBodegas.Count != nombresBodegas.Distinct(StringComparer.OrdinalIgnoreCase).Count())
            return Conflict("No puede repetir nombres de bodegas en la misma nave.");

        foreach (var bodega in dto.Bodegas)
        {
            bodega.Nombre = bodega.Nombre.Trim();

            if (bodega.CargaActual > bodega.CargaMaxima)
                return BadRequest($"La carga actual de la bodega {bodega.Nombre} no puede superar la carga maxima.");
        }

        var existeNViaje = await _context.Naves
            .AnyAsync(nave => nave.NViaje == dto.NViaje);

        if (existeNViaje)
            return Conflict("Ya existe una nave con ese numero de viaje.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var nave = new Nave
        {
            NViaje = dto.NViaje,
            Nombre = dto.Nombre,
            TipoCarga = dto.TipoCarga,
            TonelajeMaximo = dto.Bodegas.Sum(bodega => bodega.CargaMaxima),
            Activo = dto.Activo,
            Estado = dto.Activo ? "Activo" : "Viaje finalizado",
            FechaCreacion = DateTime.Now
        };

        _context.Naves.Add(nave);
        await _context.SaveChangesAsync();

        var bodegas = dto.Bodegas.Select(bodega => new Bodega
        {
            IdNave = nave.IdNave,
            Nombre = bodega.Nombre,
            CargaMaxima = bodega.CargaMaxima,
            CargaActual = bodega.CargaActual,
            Activo = bodega.Activo
        });

        _context.Bodegas.AddRange(bodegas);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return CreatedAtAction(nameof(GetNave), new { id = nave.IdNave }, nave);
    }
}
