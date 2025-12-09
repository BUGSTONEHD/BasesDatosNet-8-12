using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Documento
{
    public int IdDocumento { get; set; }

    public string? NombreDocumento { get; set; }

    public string? TipoDocumento { get; set; }

    public string? NumeroDocumento { get; set; }

    public DateOnly? FechaCreacion { get; set; }

    public string? Estado { get; set; }

    public int? Propietario { get; set; }

    public virtual Cliente? PropietarioNavigation { get; set; }
}
