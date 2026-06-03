namespace OperacionesBarcos.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public class CreateOperacionDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un formulario valido.")]
    public int IdFormulario { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una nave valida.")]
    public int IdNave { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una bodega valida.")]
    public int IdBodega { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un tipo de operacion valido.")]
    public int IdTipoOperacion { get; set; }

    [Range(0.01, 9999999999.99, ErrorMessage = "El tonelaje debe ser mayor a 0.")]
    public decimal Tonelaje { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un usuario valido.")]
    public int? IdUsuario { get; set; }

    public string? Observaciones { get; set; }
}
