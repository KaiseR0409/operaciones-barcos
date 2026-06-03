namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateBodegaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una nave valida.")]
    public int IdNave { get; set; }

    [Required(ErrorMessage = "El nombre de la bodega es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la bodega no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Range(0.01, 9999999999.99, ErrorMessage = "La carga maxima debe ser mayor a 0.")]
    public decimal CargaMaxima { get; set; }

    [Range(0, 9999999999.99, ErrorMessage = "La carga actual no puede ser negativa.")]
    public decimal CargaActual { get; set; } = 0;

    public bool Activo { get; set; } = true;
}
