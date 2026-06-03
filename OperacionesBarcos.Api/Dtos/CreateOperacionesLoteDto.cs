namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateOperacionesLoteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una nave valida.")]
    public int IdNave { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un usuario valido.")]
    public int? IdUsuario { get; set; }

    [Required(ErrorMessage = "Debe agregar al menos una operacion.")]
    [MinLength(1, ErrorMessage = "Debe agregar al menos una operacion.")]
    public List<CreateOperacionLoteItemDto> Operaciones { get; set; } = new();
}

public class CreateOperacionLoteItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una bodega valida.")]
    public int IdBodega { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un tipo de operacion valido.")]
    public int IdTipoOperacion { get; set; }

    [Range(0.01, 9999999999.99, ErrorMessage = "El tonelaje debe ser mayor a 0.")]
    public decimal Tonelaje { get; set; }

    public string? Observaciones { get; set; }

    [Required(ErrorMessage = "El turno es obligatorio.")]
    [StringLength(50, ErrorMessage = "El turno no puede superar los 50 caracteres.")]
    public string Turno { get; set; } = null!;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(50, ErrorMessage = "El estado no puede superar los 50 caracteres.")]
    public string Estado { get; set; } = "En Progreso";
}
