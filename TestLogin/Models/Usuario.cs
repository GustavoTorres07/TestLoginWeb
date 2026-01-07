using System;
using System.Collections.Generic;

namespace TestLogin.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string ClaveHash { get; set; } = null!;

    public int IdRol { get; set; }

    public int IdNacionalidad { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaRegistro { get; set; }
}
