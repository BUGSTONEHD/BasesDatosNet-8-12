using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Zonatrabajo
{
    public int IdZona { get; set; }

    public string? NombreZona { get; set; }

    public int? TrabajadoresZona { get; set; }

    public virtual Trabajador? TrabajadoresZonaNavigation { get; set; }
}
