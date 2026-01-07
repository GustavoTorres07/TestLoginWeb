using System;
using System.Collections.Generic;

namespace TestLogin.Models;

public partial class RefreshToken
{
    public int? IdToken { get; set; }

    public int? IdUsuario { get; set; }

    public DateTime? FechaExpiracion { get; set; }

    public bool? EsRevocado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
