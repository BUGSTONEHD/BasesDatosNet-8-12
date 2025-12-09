using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Trabajador
{
    public int IdTrabajador { get; set; }

    public int? TareasAsignadas { get; set; }

    public string? Especialidad { get; set; }

    public int? RecursosAsignados { get; set; }

    public virtual Usuario IdTrabajadorNavigation { get; set; } = null!;

    public virtual ICollection<Zonatrabajo> Zonatrabajos { get; set; } = new List<Zonatrabajo>();
}
