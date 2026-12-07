using System;
using System.Collections.Generic;

namespace music_hub.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string Nome { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Seguidor> Seguidor { get; set; } = new List<Seguidor>();
}
