using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Version
{
    public int IdVersion { get; set; }

    public DateOnly? FechaCreacion { get; set; }

    public string? DescripcionVersion { get; set; }

    public string? EstadoVersion { get; set; }

    public virtual ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
}
