using System;
using System.Collections.Generic;

namespace BasesDatosNet.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Correo { get; set; } = null!;

    public string DocumentoIdentidad { get; set; } = null!;

    public string? NombreCompleto { get; set; }

    public string? TipoDocumento { get; set; }

    public string? Contrasena { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public string? Estado { get; set; }

    public string? Rol { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Director? Director { get; set; }

    public virtual Supervisor? Supervisor { get; set; }

    public virtual Trabajador? Trabajador { get; set; }
}
