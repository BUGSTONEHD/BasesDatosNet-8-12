using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public int? Proyectos { get; set; }

    public int? Documentos { get; set; }

    public virtual ICollection<Documento> DocumentosNavigation { get; set; } = new List<Documento>();

    public virtual Usuario IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
