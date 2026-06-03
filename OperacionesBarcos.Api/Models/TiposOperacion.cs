using System;
using System.Collections.Generic;

namespace OperacionesBarcos.Api.Models;

public partial class TiposOperacion
{
    public int IdTipoOperacion { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Operacion> Operacions { get; set; } = new List<Operacion>();
}
