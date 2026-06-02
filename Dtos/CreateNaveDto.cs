namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateNaveDto
{
    [Required(ErrorMessage = "La patente es obligatoria.")]
    [StringLength(50, ErrorMessage = "La patente no puede superar los 50 caracteres.")]
    public string Patente { get; set; } = null!;

    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(100, ErrorMessage = "El tipo de carga no puede superar los 100 caracteres.")]
    public string? TipoCarga { get; set; }

    [Range(0.01, 9999999999.99, ErrorMessage = "El tonelaje maximo debe ser mayor a 0.")]
    public decimal TonelajeMaximo { get; set; }

    public bool Activo { get; set; } = true;
}
