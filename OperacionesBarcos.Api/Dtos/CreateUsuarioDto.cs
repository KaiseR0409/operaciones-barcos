namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateUsuarioDto
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato valido.")]
    [StringLength(150, ErrorMessage = "El email no puede superar los 150 caracteres.")]
    public string Email { get; set; } = null!;

    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "La password es obligatoria.")]
    [MinLength(6, ErrorMessage = "La password debe tener al menos 6 caracteres.")]
    [StringLength(255, ErrorMessage = "La password no puede superar los 255 caracteres.")]
    public string Password { get; set; } = null!;

    public bool Activo { get; set; } = true;
}
