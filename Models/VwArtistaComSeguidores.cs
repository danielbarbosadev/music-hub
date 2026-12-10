using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class VwArtistaComSeguidores
{
    public int IdArtista { get; set; }

    public string Nome { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public int? Seguidores { get; set; }
}
