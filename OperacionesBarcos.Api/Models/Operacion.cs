using System;
using System.Collections.Generic;

namespace OperacionesBarcos.Api.Models;

public partial class Operacion
{
    public int IdOperacion { get; set; }

    public int IdFormulario { get; set; }

    public int IdNave { get; set; }

    public int IdBodega { get; set; }

    public int IdTipoOperacion { get; set; }

    public decimal Tonelaje { get; set; }

    public DateTime FechaOperacion { get; set; }

    public int? IdUsuario { get; set; }

    public string? Observaciones { get; set; }

    public string Turno { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public virtual Bodega IdBodegaNavigation { get; set; } = null!;

    public virtual Formulario IdFormularioNavigation { get; set; } = null!;

    public virtual Nave IdNaveNavigation { get; set; } = null!;

    public virtual TiposOperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
