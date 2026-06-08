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
    public async Task<ActionResult<IEnumerable<object>>> GetOperaciones()
    {
        var operaciones = await _context.Operacion
            .Select(operacion => new
            {
                operacion.IdOperacion,
                operacion.IdFormulario,
                operacion.IdNave,
                operacion.IdBodega,
                operacion.IdTipoOperacion,
                operacion.Tonelaje,
                operacion.FechaOperacion,
                operacion.IdUsuario,
                operacion.Observaciones,
                operacion.Turno,
                operacion.Estado,
                IdBodegaNavigation = new
                {
                    operacion.IdBodegaNavigation.IdBodega,
                    operacion.IdBodegaNavigation.Nombre,
                    operacion.IdBodegaNavigation.CargaMaxima,
                    operacion.IdBodegaNavigation.CargaActual,
                    operacion.IdBodegaNavigation.Activo
                },
                IdFormularioNavigation = new
                {
                    operacion.IdFormularioNavigation.IdFormulario,
                    operacion.IdFormularioNavigation.Fecha,
                    operacion.IdFormularioNavigation.Estado,
                    operacion.IdFormularioNavigation.Observaciones
                },
                IdNaveNavigation = new
                {
                    operacion.IdNaveNavigation.IdNave,
                    operacion.IdNaveNavigation.NViaje,
                    operacion.IdNaveNavigation.Nombre,
                    operacion.IdNaveNavigation.Estado,
                    operacion.IdNaveNavigation.Activo
                },
                IdTipoOperacionNavigation = new
                {
                    operacion.IdTipoOperacionNavigation.IdTipoOperacion,
                    operacion.IdTipoOperacionNavigation.Nombre,
                    operacion.IdTipoOperacionNavigation.Descripcion
                },
                IdUsuarioNavigation = operacion.IdUsuarioNavigation == null
                    ? null
                    : new
                    {
                        operacion.IdUsuarioNavigation.IdUsuario,
                        operacion.IdUsuarioNavigation.Email,
                        operacion.IdUsuarioNavigation.Nombre,
                        operacion.IdUsuarioNavigation.Activo
                    }
            })
            .ToListAsync();

        return Ok(operaciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetOperacion(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var operacion = await _context.Operacion
            .Where(operacion => operacion.IdOperacion == id)
            .Select(operacion => new
            {
                operacion.IdOperacion,
                operacion.IdFormulario,
                operacion.IdNave,
                operacion.IdBodega,
                operacion.IdTipoOperacion,
                operacion.Tonelaje,
                operacion.FechaOperacion,
                operacion.IdUsuario,
                operacion.Observaciones,
                operacion.Turno,
                operacion.Estado,
                IdBodegaNavigation = new
                {
                    operacion.IdBodegaNavigation.IdBodega,
                    operacion.IdBodegaNavigation.Nombre,
                    operacion.IdBodegaNavigation.CargaMaxima,
                    operacion.IdBodegaNavigation.CargaActual,
                    operacion.IdBodegaNavigation.Activo
                },
                IdFormularioNavigation = new
                {
                    operacion.IdFormularioNavigation.IdFormulario,
                    operacion.IdFormularioNavigation.Fecha,
                    operacion.IdFormularioNavigation.Estado,
                    operacion.IdFormularioNavigation.Observaciones
                },
                IdNaveNavigation = new
                {
                    operacion.IdNaveNavigation.IdNave,
                    operacion.IdNaveNavigation.NViaje,
                    operacion.IdNaveNavigation.Nombre,
                    operacion.IdNaveNavigation.Estado,
                    operacion.IdNaveNavigation.Activo
                },
                IdTipoOperacionNavigation = new
                {
                    operacion.IdTipoOperacionNavigation.IdTipoOperacion,
                    operacion.IdTipoOperacionNavigation.Nombre,
                    operacion.IdTipoOperacionNavigation.Descripcion
                },
                IdUsuarioNavigation = operacion.IdUsuarioNavigation == null
                    ? null
                    : new
                    {
                        operacion.IdUsuarioNavigation.IdUsuario,
                        operacion.IdUsuarioNavigation.Email,
                        operacion.IdUsuarioNavigation.Nombre,
                        operacion.IdUsuarioNavigation.Activo
                    }
            })
            .FirstOrDefaultAsync();

        if (operacion == null)
            return NotFound();

        return Ok(operacion);
    }

    [HttpPost]
    public async Task<ActionResult<Operacion>> CreateOperacion(CreateOperacionDto dto)
    {
        dto.Observaciones = dto.Observaciones?.Trim();
        dto.Turno = dto.Turno.Trim();
        dto.Estado = dto.Estado.Trim();

        if (!EsEstadoOperacionValido(dto.Estado))
            return BadRequest("El estado de la operacion debe ser En Progreso o Terminado.");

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
            Turno = dto.Turno,
            Estado = dto.Estado,
            FechaOperacion = DateTime.Now
        };

        _context.Operacion.Add(operacion);
        await _context.SaveChangesAsync();
        await ActualizarEstadoNave(dto.IdNave);

        return CreatedAtAction(nameof(GetOperacion), new { id = operacion.IdOperacion }, operacion);
    }

    [HttpPost("lote")]
    public async Task<ActionResult<IEnumerable<Operacion>>> CreateOperacionesLote(CreateOperacionesLoteDto dto)
    {
        if (dto.Operaciones.Count == 0)
            return BadRequest("Debe agregar al menos una operacion.");

        var nave = await _context.Naves.FindAsync(dto.IdNave);

        if (nave == null)
            return BadRequest("La nave indicada no existe.");

        if (!nave.Activo)
            return BadRequest("La nave indicada no esta activa.");

        if (dto.IdUsuario.HasValue)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(usuario => usuario.IdUsuario == dto.IdUsuario.Value);

            if (!usuarioExiste)
                return BadRequest("El usuario indicado no existe.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var operacionesCreadas = new List<Operacion>();

        foreach (var item in dto.Operaciones)
        {
            item.Observaciones = item.Observaciones?.Trim();
            item.Turno = item.Turno.Trim();
            item.Estado = item.Estado.Trim();

            if (!EsEstadoOperacionValido(item.Estado))
                return BadRequest("El estado de la operacion debe ser En Progreso o Terminado.");

            var bodega = await _context.Bodegas.FindAsync(item.IdBodega);

            if (bodega == null)
                return BadRequest("La bodega indicada no existe.");

            var tipoOperacion = await _context.TiposOperacion.FindAsync(item.IdTipoOperacion);

            if (tipoOperacion == null)
                return BadRequest("El tipo de operacion indicado no existe.");

            if (bodega.IdNave != dto.IdNave)
                return BadRequest("La bodega indicada no pertenece a la nave indicada.");

            if (!bodega.Activo)
                return BadRequest("La bodega indicada no esta activa.");

            var nombreTipoOperacion = tipoOperacion.Nombre.Trim();

            if (nombreTipoOperacion.Equals("Carga", StringComparison.OrdinalIgnoreCase))
            {
                if (bodega.CargaActual + item.Tonelaje > bodega.CargaMaxima)
                    return BadRequest("La carga supera la capacidad maxima de la bodega.");

                bodega.CargaActual += item.Tonelaje;
            }
            else if (nombreTipoOperacion.Equals("Descarga", StringComparison.OrdinalIgnoreCase))
            {
                if (bodega.CargaActual - item.Tonelaje < 0)
                    return BadRequest("No se puede descargar mas tonelaje del disponible en la bodega.");

                bodega.CargaActual -= item.Tonelaje;
            }

            var formulario = new Formulario
            {
                IdNave = dto.IdNave,
                IdUsuario = dto.IdUsuario,
                Observaciones = item.Observaciones,
                Estado = item.Estado,
                Fecha = DateTime.Now
            };

            _context.Formularios.Add(formulario);
            await _context.SaveChangesAsync();

            var operacion = new Operacion
            {
                IdFormulario = formulario.IdFormulario,
                IdNave = dto.IdNave,
                IdBodega = item.IdBodega,
                IdTipoOperacion = item.IdTipoOperacion,
                Tonelaje = item.Tonelaje,
                IdUsuario = dto.IdUsuario,
                Observaciones = item.Observaciones,
                Turno = item.Turno,
                Estado = item.Estado,
                FechaOperacion = DateTime.Now
            };

            _context.Operacion.Add(operacion);
            operacionesCreadas.Add(operacion);
        }

        await _context.SaveChangesAsync();
        await ActualizarEstadoNave(dto.IdNave);
        await transaction.CommitAsync();

        return CreatedAtAction(nameof(GetOperaciones), operacionesCreadas);
    }

    [HttpPatch("{id}/estado")]
    public async Task<ActionResult<object>> UpdateEstadoOperacion(int id, UpdateOperacionEstadoDto dto)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        dto.Estado = dto.Estado.Trim();

        if (!EsEstadoOperacionValido(dto.Estado))
            return BadRequest("El estado de la operacion debe ser En Progreso o Terminado.");

        var operacion = await _context.Operacion
            .Include(operacion => operacion.IdFormularioNavigation)
            .FirstOrDefaultAsync(operacion => operacion.IdOperacion == id);

        if (operacion == null)
            return NotFound();

        operacion.Estado = dto.Estado;

        if (operacion.IdFormularioNavigation != null)
            operacion.IdFormularioNavigation.Estado = dto.Estado;

        await _context.SaveChangesAsync();
        await ActualizarEstadoNave(operacion.IdNave);

        return Ok(new
        {
            operacion.IdOperacion,
            operacion.IdNave,
            operacion.Estado
        });
    }

    private static bool EsEstadoOperacionValido(string estado)
    {
        return estado.Equals("En Progreso", StringComparison.OrdinalIgnoreCase) ||
            estado.Equals("Terminado", StringComparison.OrdinalIgnoreCase);
    }

    private async Task ActualizarEstadoNave(int idNave)
    {
        var nave = await _context.Naves.FindAsync(idNave);

        if (nave == null)
            return;

        var operaciones = await _context.Operacion
            .Where(operacion => operacion.IdNave == idNave)
            .ToListAsync();

        var viajeFinalizado = operaciones.Count > 0 &&
            operaciones.All(operacion => operacion.Estado.Equals("Terminado", StringComparison.OrdinalIgnoreCase));

        nave.Activo = !viajeFinalizado;
        nave.Estado = viajeFinalizado ? "Viaje finalizado" : "Activo";

        await _context.SaveChangesAsync();
    }
}
