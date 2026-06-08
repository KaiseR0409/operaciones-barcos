namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class UpdateOperacionEstadoDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(50, ErrorMessage = "El estado no puede superar los 50 caracteres.")]
    public string Estado { get; set; } = null!;
}
