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
public class FormularioController : ControllerBase
{
    private readonly AppDbContext _context;

    public FormularioController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Formulario>>> GetFormularios()
    {
        return await _context.Formularios
            .Include(formulario => formulario.IdNaveNavigation)
            .Include(formulario => formulario.IdUsuarioNavigation)
            .Include(formulario => formulario.Operacions)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Formulario>> GetFormulario(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var formulario = await _context.Formularios.FindAsync(id);

        if (formulario == null)
            return NotFound();

        return formulario;
    }

    [HttpPost]
    public async Task<ActionResult<Formulario>> CreateFormulario(CreateFormularioDto dto)
    {
        dto.Estado = dto.Estado.Trim();
        dto.Observaciones = dto.Observaciones?.Trim();

        var naveExiste = await _context.Naves.AnyAsync(nave => nave.IdNave == dto.IdNave);

        if (!naveExiste)
            return BadRequest("La nave indicada no existe.");

        if (dto.IdUsuario.HasValue)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(usuario => usuario.IdUsuario == dto.IdUsuario.Value);

            if (!usuarioExiste)
                return BadRequest("El usuario indicado no existe.");
        }

        var formulario = new Formulario
        {
            IdNave = dto.IdNave,
            IdUsuario = dto.IdUsuario,
            Observaciones = dto.Observaciones,
            Estado = dto.Estado,
            Fecha = DateTime.Now
        };

        _context.Formularios.Add(formulario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFormulario), new { id = formulario.IdFormulario }, formulario);
    }
}
