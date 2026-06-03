using System.ComponentModel.DataAnnotations;

namespace OperacionesBarcos.Api.Dtos;

public class LoginUsuarioDto
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato valido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "La password es obligatoria.")]
    public string Password { get; set; } = null!;
}
