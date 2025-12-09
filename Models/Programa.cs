using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Programa
{
    public int IdPrograma { get; set; }

    public string? NombrePrograma { get; set; }

    public string? DescripcionPrograma { get; set; }

    public string? PrioridadPrograma { get; set; }

    public int? ProyectoAsociado { get; set; }

    public DateOnly? FechaImplementacion { get; set; }

    public virtual Proyecto? ProyectoAsociadoNavigation { get; set; }
}
