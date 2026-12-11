using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Admin
{
    public int IdAdministrador { get; set; }

    public string Nif { get; set; } = null!;

    public string TipoUsuario { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
