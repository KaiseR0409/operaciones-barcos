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
public class OperacionController : ControllerBase
{
    private readonly AppDbContext _context;

    public OperacionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Operacion>>> GetOperaciones()
    {
        return await _context.Operacion
            .Include(operacion => operacion.IdFormularioNavigation)
            .Include(operacion => operacion.IdNaveNavigation)
            .Include(operacion => operacion.IdBodegaNavigation)
            .Include(operacion => operacion.IdTipoOperacionNavigation)
            .Include(operacion => operacion.IdUsuarioNavigation)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Operacion>> GetOperacion(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var operacion = await _context.Operacion.FindAsync(id);

        if (operacion == null)
            return NotFound();

        return operacion;
    }

    [HttpPost]
    public async Task<ActionResult<Operacion>> CreateOperacion(CreateOperacionDto dto)
    {
        dto.Observaciones = dto.Observaciones?.Trim();

        var formulario = await _context.Formularios.FindAsync(dto.IdFormulario);

        if (formulario == null)
            return BadRequest("El formulario indicado no existe.");

        var nave = await _context.Naves.FindAsync(dto.IdNave);

        if (nave == null)
            return BadRequest("La nave indicada no existe.");

        var bodega = await _context.Bodegas.FindAsync(dto.IdBodega);

        if (bodega == null)
            return BadRequest("La bodega indicada no existe.");

        var tipoOperacion = await _context.TiposOperacion.FindAsync(dto.IdTipoOperacion);

        if (tipoOperacion == null)
            return BadRequest("El tipo de operacion indicado no existe.");

        if (dto.IdUsuario.HasValue)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(usuario => usuario.IdUsuario == dto.IdUsuario.Value);

            if (!usuarioExiste)
                return BadRequest("El usuario indicado no existe.");
        }

        if (bodega.IdNave != dto.IdNave)
            return BadRequest("La bodega indicada no pertenece a la nave indicada.");

        if (formulario.IdNave != dto.IdNave)
            return BadRequest("El formulario indicado no pertenece a la nave indicada.");

        if (!nave.Activo)
            return BadRequest("La nave indicada no esta activa.");

        if (!bodega.Activo)
            return BadRequest("La bodega indicada no esta activa.");

        var nombreTipoOperacion = tipoOperacion.Nombre.Trim();

        if (nombreTipoOperacion.Equals("Carga", StringComparison.OrdinalIgnoreCase))
        {
            if (bodega.CargaActual + dto.Tonelaje > bodega.CargaMaxima)
                return BadRequest("La carga supera la capacidad maxima de la bodega.");

            bodega.CargaActual += dto.Tonelaje;
        }
        else if (nombreTipoOperacion.Equals("Descarga", StringComparison.OrdinalIgnoreCase))
        {
            if (bodega.CargaActual - dto.Tonelaje < 0)
                return BadRequest("No se puede descargar mas tonelaje del disponible en la bodega.");

            bodega.CargaActual -= dto.Tonelaje;
        }

        var operacion = new Operacion
        {
            IdFormulario = dto.IdFormulario,
            IdNave = dto.IdNave,
            IdBodega = dto.IdBodega,
            IdTipoOperacion = dto.IdTipoOperacion,
            Tonelaje = dto.Tonelaje,
            IdUsuario = dto.IdUsuario,
            Observaciones = dto.Observaciones,
            FechaOperacion = DateTime.Now
        };

        _context.Operacion.Add(operacion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOperacion), new { id = operacion.IdOperacion }, operacion);
    }
}
