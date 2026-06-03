namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateFormularioDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una nave valida.")]
    public int IdNave { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un usuario valido.")]
    public int? IdUsuario { get; set; }

    public string? Observaciones { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(50, ErrorMessage = "El estado no puede superar los 50 caracteres.")]
    public string Estado { get; set; } = "Abierto";
}
