using System;
using System.Collections.Generic;

namespace OperacionesBarcos.Api.Models;

public partial class Nave
{
    public int IdNave { get; set; }

    public string NViaje { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? TipoCarga { get; set; }

    public decimal TonelajeMaximo { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Bodega> Bodegas { get; set; } = new List<Bodega>();

    public virtual ICollection<Formulario> Formularios { get; set; } = new List<Formulario>();

    public virtual ICollection<Operacion> Operacions { get; set; } = new List<Operacion>();
}
