using System;
using System.Collections.Generic;

namespace OperacionesBarcos.Api.Models;

public partial class Formulario
{
    public int IdFormulario { get; set; }

    public int IdNave { get; set; }

    public DateTime Fecha { get; set; }

    public int? IdUsuario { get; set; }

    public string? Observaciones { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Nave IdNaveNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<Operacion> Operacions { get; set; } = new List<Operacion>();
}
