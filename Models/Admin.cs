using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Admin
{
    public int IdAdmin { get; set; }

    public string? Nif { get; set; }

    public byte TipoPerfil { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
