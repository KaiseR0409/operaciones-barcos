using System;
using System.Collections.Generic;

namespace OperacionesBarcos.Api.Models;

public partial class Bodega
{
    public int IdBodega { get; set; }

    public int IdNave { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal CargaMaxima { get; set; }

    public decimal CargaActual { get; set; }

    public bool Activo { get; set; }

    public virtual Nave IdNaveNavigation { get; set; } = null!;

    public virtual ICollection<Operacion> Operacions { get; set; } = new List<Operacion>();
}
