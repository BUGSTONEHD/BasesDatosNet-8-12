using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Proyecto
{
    public int IdProyecto { get; set; }

    public string? NombreProyecto { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? EstadoProyecto { get; set; }

    public string? Prioridad { get; set; }

    public int? Version { get; set; }

    public int? Recursos { get; set; }

    public int? Programas { get; set; }

    public int? Tareas { get; set; }

    public virtual ICollection<Programa> ProgramasNavigation { get; set; } = new List<Programa>();

    public virtual ICollection<Tarea> TareasNavigation { get; set; } = new List<Tarea>();

    public virtual Version? VersionNavigation { get; set; }
}
