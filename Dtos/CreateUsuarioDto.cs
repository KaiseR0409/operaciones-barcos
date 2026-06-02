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

    public bool Activo { get; set; } = true;
}
