namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateNaveConBodegasDto
{
    [Required(ErrorMessage = "El numero de viaje es obligatorio.")]
    [StringLength(50, ErrorMessage = "El numero de viaje no puede superar los 50 caracteres.")]
    public string NViaje { get; set; } = null!;

    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(100, ErrorMessage = "El tipo de carga no puede superar los 100 caracteres.")]
    public string? TipoCarga { get; set; }

    public bool Activo { get; set; } = true;

    [Required(ErrorMessage = "Debe agregar al menos una bodega.")]
    [MinLength(1, ErrorMessage = "Debe agregar al menos una bodega.")]
    public List<CreateBodegaParaNaveDto> Bodegas { get; set; } = new();
}

public class CreateBodegaParaNaveDto
{
    [Required(ErrorMessage = "El nombre de la bodega es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la bodega no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Range(0.01, 9999999999.99, ErrorMessage = "La carga maxima debe ser mayor a 0.")]
    public decimal CargaMaxima { get; set; }

    [Range(0, 9999999999.99, ErrorMessage = "La carga actual no puede ser negativa.")]
    public decimal CargaActual { get; set; } = 0;

    public bool Activo { get; set; } = true;
}
