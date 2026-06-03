using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperacionesBarcos.Api.Data;
using OperacionesBarcos.Api.Dtos;
using OperacionesBarcos.Api.Services;

namespace OperacionesBarcos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;
    private readonly PasswordService _passwordService;

    public AuthController(AppDbContext context, JwtService jwtService, PasswordService passwordService)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordService = passwordService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginUsuarioDto dto)
    {
        var email = dto.Email.Trim();
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.Email == email);

        if (usuario == null || !usuario.Activo || string.IsNullOrWhiteSpace(usuario.password))
            return Unauthorized("Credenciales invalidas.");

        var passwordValida = _passwordService.IsHashed(usuario.password)
            ? _passwordService.VerifyPassword(dto.Password, usuario.password)
            : usuario.password == dto.Password;

        if (!passwordValida)
            return Unauthorized("Credenciales invalidas.");

        if (!_passwordService.IsHashed(usuario.password))
        {
            usuario.password = _passwordService.HashPassword(dto.Password);
            await _context.SaveChangesAsync();
        }

        var token = _jwtService.GenerateToken(usuario);

        return new AuthResponseDto
        {
            Token = token.Token,
            Expiration = token.Expiration,
            IdUsuario = usuario.IdUsuario,
            Email = usuario.Email,
            Nombre = usuario.Nombre
        };
    }
}
