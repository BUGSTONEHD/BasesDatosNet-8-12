using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Recurso
{
    public int IdRecurso { get; set; }

    public string? NombreRecurso { get; set; }

    public string? EstadoRecurso { get; set; }

    public string? TipoRecurso { get; set; }

    public int? CantidadRecurso { get; set; }

    public virtual ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
