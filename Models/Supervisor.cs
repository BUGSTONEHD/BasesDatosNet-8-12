using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Supervisor
{
    public int IdSupervisor { get; set; }

    public int? SupervisionProyectos { get; set; }

    public int? Autorizaciones { get; set; }

    public virtual Usuario IdSupervisorNavigation { get; set; } = null!;
}
