using System;
using System.Collections.Generic;

namespace TestLogin.Models;

public partial class Rol
{
    public int? IdRol { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    public virtual Usuario? IdRolNavigation { get; set; }
}
