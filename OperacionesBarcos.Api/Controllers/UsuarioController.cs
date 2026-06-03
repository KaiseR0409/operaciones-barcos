using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperacionesBarcos.Api.Data;
using OperacionesBarcos.Api.Dtos;
using OperacionesBarcos.Api.Models;
using OperacionesBarcos.Api.Services;

namespace OperacionesBarcos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;

    public UsuarioController(AppDbContext context, PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    {
        return await _context.Usuarios
            .Include(usuario => usuario.Formularios)
            .Include(usuario => usuario.Operacions)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    {
        if (id <= 0)
            return BadRequest("El id debe ser mayor a 0.");

        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return NotFound();

        return usuario;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<Usuario>> CreateUsuario(CreateUsuarioDto dto)
    {
        dto.Email = dto.Email.Trim();
        dto.Nombre = dto.Nombre?.Trim();

        if (string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("La password es obligatoria.");

        var existeEmail = await _context.Usuarios
            .AnyAsync(usuario => usuario.Email == dto.Email);

        if (existeEmail)
            return Conflict("Ya existe un usuario con ese email.");

        var usuario = new Usuario
        {
            Email = dto.Email,
            Nombre = dto.Nombre,
            Activo = dto.Activo,
            FechaCreacion = DateTime.Now,
            password = _passwordService.HashPassword(dto.Password)
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUsuario), new { id = usuario.IdUsuario }, usuario);
    }
}
