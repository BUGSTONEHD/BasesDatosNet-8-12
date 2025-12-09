using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Director
{
    public int IdDirector { get; set; }

    public int? GestionProgramas { get; set; }

    public int? ZonasCargo { get; set; }

    public virtual Usuario IdDirectorNavigation { get; set; } = null!;
}
