namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateTipoOperacionDto
{
    [Required(ErrorMessage = "El nombre del tipo de operacion es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = null!;

    [StringLength(200, ErrorMessage = "La descripcion no puede superar los 200 caracteres.")]
    public string? Descripcion { get; set; }
}
