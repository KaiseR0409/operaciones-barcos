using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OperacionesBarcos.Api.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Email { get; set; } = null!;

    public string? Nombre { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    [JsonIgnore]
    public string? password { get; set; }

    public virtual ICollection<Formulario> Formularios { get; set; } = new List<Formulario>();

    public virtual ICollection<Operacion> Operacions { get; set; } = new List<Operacion>();
}
