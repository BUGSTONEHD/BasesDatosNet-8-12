using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Tarea
{
    public int IdTarea { get; set; }

    public string? DescripcionTarea { get; set; }

    public DateOnly? FechaAsignacion { get; set; }

    public DateOnly? FechaEntrega { get; set; }

    public string? Estado { get; set; }

    public string? EvidenciaTarea { get; set; }

    public int? RecursoTarea { get; set; }

    public int? Proyecto { get; set; }

    public virtual Proyecto? ProyectoNavigation { get; set; }

    public virtual Recurso? RecursoTareaNavigation { get; set; }
}
