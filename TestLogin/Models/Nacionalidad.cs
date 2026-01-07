using System;
using System.Collections.Generic;

namespace TestLogin.Models;

public partial class Nacionalidad
{
    public int? IdNacionalidad { get; set; }

    public string? Nombre { get; set; }

    public bool? Activo { get; set; }

    public virtual Usuario? IdNacionalidadNavigation { get; set; }
}
