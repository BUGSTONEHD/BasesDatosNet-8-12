using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int? IdCliente { get; set; }

    public string? NombreCliente { get; set; }

    public DateOnly? FechaPago { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }
}
